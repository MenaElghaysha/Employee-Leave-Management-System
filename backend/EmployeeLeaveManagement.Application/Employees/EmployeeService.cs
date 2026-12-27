using EmployeeLeaveManagement.Application.Auditing;
using EmployeeLeaveManagement.Application.Common;
using EmployeeLeaveManagement.Application.Leave;

using Microsoft.EntityFrameworkCore;
using EmployeeLeaveManagement.Domain.Entities;
using EmployeeLeaveManagement.Domain.Enums;
using EmployeeLeaveManagement.Domain.Exception;

namespace EmployeeLeaveManagement.Application.Employees;

public class EmployeeService(
    IAppDbContext db, ICurrentUser currentUser, AuditService audit,
    LeaveRequestService leaveRequests, IPasswordService passwords)
{
    /// <summary>Administrators see everyone. Managers see only their own team.</summary>
    public Task<PagedResult<EmployeeListDto>> ListAsync(EmployeeQuery query, CancellationToken ct)
    {
        var employees = db.Employees.AsNoTracking();

        if (currentUser.Role != Role.Administrator)
            employees = employees.Where(e => e.ManagerId == currentUser.EmployeeId);
        if (query.DepartmentId is { } departmentId)
            employees = employees.Where(e => e.DepartmentId == departmentId);
        if (query.Role is { } role)
            employees = employees.Where(e => e.User.Role == role);
        if (query.IsActive is { } isActive)
            employees = employees.Where(e => e.IsActive == isActive);
        if (query.ManagerId is { } managerId)
            employees = employees.Where(e => e.ManagerId == managerId);
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var pattern = query.Search.ToLikePattern();
            employees = employees.Where(e =>
                EF.Functions.Like(e.FullName, pattern, QueryExtensions.LikeEscape) ||
                EF.Functions.Like(e.Email, pattern, QueryExtensions.LikeEscape));
        }

        var sorted = query.SortBy?.ToLowerInvariant() switch
        {
            "id" => employees.SortBy(e => e.Id, query.SortDesc),
            "email" => employees.SortBy(e => e.Email, query.SortDesc),
            "department" => employees.SortBy(e => e.Department.Name, query.SortDesc),
            "jobtitle" => employees.SortBy(e => e.JobTitle, query.SortDesc),
            "hiredate" => employees.SortBy(e => e.HireDate, query.SortDesc),
            _ => employees.SortBy(e => e.FullName, query.SortDesc)
        };

        return sorted.ThenBy(e => e.Id)
            .Select(e => new EmployeeListDto(
                e.Id, e.FullName, e.Email, e.Department.Name, e.JobTitle, e.HireDate,
                e.Manager == null ? null : e.Manager.FullName, e.User.Role, e.IsActive))
            .ToPagedAsync(query, ct);
    }

    public Task<List<ManagerDto>> ListManagersAsync(CancellationToken ct) =>
        db.Employees
            .Where(e => e.IsActive && e.User.Role != Role.Employee)
            .OrderBy(e => e.FullName)
            .Select(e => new ManagerDto(e.Id, e.FullName))
            .ToListAsync(ct);

    public async Task<EmployeeDetailsDto> GetAsync(int id, CancellationToken ct)
    {
        await EnsureCanViewAsync(id, ct);

        return await db.Employees
            .Where(e => e.Id == id)
            .Select(e => new EmployeeDetailsDto(
                e.Id, e.FullName, e.Email, e.DepartmentId, e.Department.Name, e.JobTitle, e.HireDate,
                e.ManagerId, e.Manager == null ? null : e.Manager.FullName, e.User.Role, e.IsActive))
            .SingleAsync(ct);
    }

    /// <summary>Administrators can view anyone, managers their team, and everyone themselves.</summary>
    public async Task EnsureCanViewAsync(int employeeId, CancellationToken ct)
    {
        if (employeeId == currentUser.EmployeeId) return;

        var isAdministrator = currentUser.Role == Role.Administrator;
        var employee = await db.Employees.AsNoTracking().SingleOrDefaultAsync(e => e.Id == employeeId, ct);

        if (employee is null && isAdministrator)
            throw new NotFoundException("Employee");
        if (!isAdministrator && employee?.ManagerId != currentUser.EmployeeId)
            throw new ForbiddenException();
    }

    public async Task<int> CreateAsync(CreateEmployeeDto dto, CancellationToken ct)
    {
        await ValidateAsync(dto, null, ct);

        await using var transaction = await db.BeginTransactionAsync(ct);
        var employee = new Employee
        {
            FullName = dto.FullName.Trim(),
            Email = Normalize(dto.Email),
            JobTitle = dto.JobTitle.Trim(),
            HireDate = dto.HireDate,
            DepartmentId = dto.DepartmentId,
            ManagerId = dto.ManagerId,
            User = new User { Role = dto.Role, PasswordHash = passwords.Hash(dto.Password) }
        };
        db.Employees.Add(employee);
        await db.SaveChangesAsync(ct);

        audit.Record("Employee created", nameof(Employee), employee.Id, employee.FullName);
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return employee.Id;
    }

    public async Task UpdateAsync(int id, UpdateEmployeeDto dto, CancellationToken ct)
    {
        var employee = await FindAsync(id, ct);
        await ValidateAsync(dto, id, ct);

        if (employee.User.Role != dto.Role)
            await ChangeRoleAsync(employee, dto.Role, ct);

        employee.FullName = dto.FullName.Trim();
        employee.Email = Normalize(dto.Email);
        employee.JobTitle = dto.JobTitle.Trim();
        employee.HireDate = dto.HireDate;
        employee.DepartmentId = dto.DepartmentId;
        employee.ManagerId = dto.ManagerId;

        audit.Record("Employee updated", nameof(Employee), id, employee.FullName);
        await db.SaveChangesAsync(ct);
    }

    /// <summary>Soft delete: blocks sign-in and cancels pending leave, but keeps all history.</summary>
    public async Task DeactivateAsync(int id, CancellationToken ct)
    {
        var employee = await FindAsync(id, ct);
        if (!employee.IsActive) return;

        if (id == currentUser.EmployeeId)
            throw new ConflictException("You cannot deactivate your own account.");
        await EnsureHasNoTeamAsync(id, ct);

        employee.IsActive = false;
        await leaveRequests.CancelPendingOfAsync(id, ct);
        audit.Record("Employee deactivated", nameof(Employee), id, employee.FullName);
        await db.SaveChangesAsync(ct);
    }

    public async Task ActivateAsync(int id, CancellationToken ct)
    {
        var employee = await FindAsync(id, ct);
        if (employee.IsActive) return;

        await EnsureManagerIsValidAsync(employee.ManagerId, id, ct);
        employee.IsActive = true;
        audit.Record("Employee activated", nameof(Employee), id, employee.FullName);
        await db.SaveChangesAsync(ct);
    }

    private async Task ChangeRoleAsync(Employee employee, Role newRole, CancellationToken ct)
    {
        if (employee.Id == currentUser.EmployeeId)
            throw new ConflictException("You cannot change your own role.");
        if (newRole == Role.Employee)
            await EnsureHasNoTeamAsync(employee.Id, ct);

        audit.Record("Role changed", nameof(User), employee.User.Id,
            $"{employee.FullName}: {employee.User.Role} → {newRole}");
        employee.User.Role = newRole;
    }

    private async Task<Employee> FindAsync(int id, CancellationToken ct) =>
        await db.Employees.Include(e => e.User).SingleOrDefaultAsync(e => e.Id == id, ct)
        ?? throw new NotFoundException("Employee");

    private async Task ValidateAsync(UpdateEmployeeDto dto, int? id, CancellationToken ct)
    {
        var email = Normalize(dto.Email);
        if (await db.Employees.AnyAsync(e => e.Email == email && e.Id != id, ct))
            throw new ConflictException("An employee with this email already exists.");
        if (!await db.Departments.AnyAsync(d => d.Id == dto.DepartmentId, ct))
            throw new BusinessRuleException("The selected department does not exist.");

        await EnsureManagerIsValidAsync(dto.ManagerId, id, ct);
    }

    private async Task EnsureManagerIsValidAsync(int? managerId, int? employeeId, CancellationToken ct)
    {
        if (managerId is null) return;

        if (!await db.Employees.AnyAsync(e => e.Id == managerId && e.IsActive && e.User.Role != Role.Employee, ct))
            throw new BusinessRuleException("The selected manager is not an active manager.");

        // Walk up the hierarchy to make sure nobody ends up managing themselves.
        for (var current = managerId; current is not null;)
        {
            if (current == employeeId)
                throw new BusinessRuleException("An employee cannot report to themselves or to someone on their team.");
            current = await db.Employees.Where(e => e.Id == current).Select(e => e.ManagerId).SingleAsync(ct);
        }
    }

    private async Task EnsureHasNoTeamAsync(int id, CancellationToken ct)
    {
        if (await db.Employees.AnyAsync(e => e.ManagerId == id && e.IsActive, ct))
            throw new ConflictException("This person still manages active employees. Assign them to another manager first.");
    }

    private static string Normalize(string email) => email.Trim().ToLowerInvariant();
}
