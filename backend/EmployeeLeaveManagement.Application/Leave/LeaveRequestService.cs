using EmployeeLeaveManagement.Application.Auditing;
using EmployeeLeaveManagement.Application.Common;
using EmployeeLeaveManagement.Domain;
using EmployeeLeaveManagement.Domain.Entities;
using EmployeeLeaveManagement.Domain.Enums;
using EmployeeLeaveManagement.Domain.Exception;

using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagement.Application.Leave;

public class LeaveRequestService(
    IAppDbContext db,
    ICurrentUser currentUser,
    AuditService audit,
    LeaveBalanceService balances,
    WorkCalendar calendar,
    TimeProvider clock)
{
    private DateTime Now => clock.GetUtcNow().UtcDateTime;

    public Task<PagedResult<LeaveRequestDto>> ListMineAsync(LeaveRequestQuery query, CancellationToken ct) =>
        ListAsync(db.LeaveRequests.Where(r => r.EmployeeId == currentUser.EmployeeId), query, ct);

    /// <summary>
    /// Administrators see all requests. Managers see only the requests of their own team.
    /// </summary>
    public Task<PagedResult<LeaveRequestDto>> ListAsync(LeaveRequestQuery query, CancellationToken ct) =>
        ListAsync(
            currentUser.Role == Role.Administrator
                ? db.LeaveRequests
                : db.LeaveRequests.Where(r => r.Employee.ManagerId == currentUser.EmployeeId),
            query, ct);

    public async Task<int> SubmitAsync(CreateLeaveRequestDto dto, CancellationToken ct)
    {
        var thisYear = Now.Year;
        if (dto.StartDate.Year != thisYear && dto.StartDate.Year != thisYear + 1)
            throw new BusinessRuleException("Leave can only be requested for this year or next year.");

        // Serializable: two parallel submissions cannot both pass the overlap and balance checks.
        await using var transaction = await db.BeginTransactionAsync(ct);

        var leaveType = await db.LeaveTypes
            .SingleOrDefaultAsync(t => t.Id == dto.LeaveTypeId && t.IsActive, ct)
            ?? throw new BusinessRuleException("The selected leave type is not available.");

        var balance = await balances.GetOrOpenAsync(
            currentUser.EmployeeId, leaveType, dto.StartDate.Year, ct);

        var existing = await db.LeaveRequests
            .Where(r => r.EmployeeId == currentUser.EmployeeId
                     && r.EndDate >= dto.StartDate
                     && r.StartDate <= dto.EndDate)
            .ToListAsync(ct);

        var request = LeaveRequest.Submit(
            balance, dto.StartDate, dto.EndDate, dto.Reason.Trim(), calendar, existing, Now);

        db.LeaveRequests.Add(request);
        await db.SaveChangesAsync(ct);

        audit.Record("Leave submitted", nameof(LeaveRequest), request.Id,
            $"{leaveType.Name}, {request.Days} day(s)");
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return request.Id;
    }

    public async Task ApproveAsync(int id, CancellationToken ct)
    {
        var request = await FindForDecisionAsync(id, ct);
        request.Approve(await balances.GetForAsync(request, ct), currentUser.EmployeeId, Now);

        audit.Record("Leave approved", nameof(LeaveRequest), id, Describe(request));
        await db.SaveChangesAsync(ct);
    }

    public async Task RejectAsync(int id, RejectLeaveRequestDto dto, CancellationToken ct)
    {
        var request = await FindForDecisionAsync(id, ct);
        request.Reject(await balances.GetForAsync(request, ct), currentUser.EmployeeId, dto.Reason, Now);

        audit.Record("Leave rejected", nameof(LeaveRequest), id, Describe(request));
        await db.SaveChangesAsync(ct);
    }

    public async Task CancelAsync(int id, CancellationToken ct)
    {
        var request = await FindAsync(id, ct);
        if (request.EmployeeId != currentUser.EmployeeId)
            throw new ForbiddenException("You can only cancel your own leave requests.");

        request.Cancel(await balances.GetForAsync(request, ct));

        audit.Record("Leave cancelled", nameof(LeaveRequest), id, Describe(request));
        await db.SaveChangesAsync(ct);
    }

    /// <summary>
    /// Used when an employee is deactivated. The caller saves the changes.
    /// </summary>
    public async Task CancelPendingOfAsync(int employeeId, CancellationToken ct)
    {
        var pending = await db.LeaveRequests
            .Include(r => r.Employee)
            .Where(r => r.EmployeeId == employeeId && r.Status == LeaveStatus.Pending)
            .ToListAsync(ct);

        foreach (var request in pending)
        {
            request.Cancel(await balances.GetForAsync(request, ct));
            audit.Record("Leave cancelled", nameof(LeaveRequest), request.Id,
                $"{Describe(request)}, employee deactivated");
        }
    }

    private async Task<LeaveRequest> FindAsync(int id, CancellationToken ct) =>
        await db.LeaveRequests
            .Include(r => r.Employee)
            .SingleOrDefaultAsync(r => r.Id == id, ct)
        ?? throw new NotFoundException("Leave request");

    /// <summary>
    /// Managers decide for their own team, administrators for everyone.
    /// Nobody decides their own request.
    /// </summary>
    private async Task<LeaveRequest> FindForDecisionAsync(int id, CancellationToken ct)
    {
        var request = await FindAsync(id, ct);

        if (request.EmployeeId == currentUser.EmployeeId)
            throw new ForbiddenException("You cannot decide on your own leave request.");

        if (currentUser.Role != Role.Administrator
            && request.Employee.ManagerId != currentUser.EmployeeId)
            throw new ForbiddenException("You can only decide on requests from your own team.");

        return request;
    }

    private static string Describe(LeaveRequest request) =>
        $"{request.Employee.FullName}, {request.Days} day(s)";

    private static Task<PagedResult<LeaveRequestDto>> ListAsync(
        IQueryable<LeaveRequest> requests, LeaveRequestQuery query, CancellationToken ct)
    {
        if (query.EmployeeId is { } employeeId)
            requests = requests.Where(r => r.EmployeeId == employeeId);

        if (query.DepartmentId is { } departmentId)
            requests = requests.Where(r => r.Employee.DepartmentId == departmentId);

        if (query.LeaveTypeId is { } leaveTypeId)
            requests = requests.Where(r => r.LeaveTypeId == leaveTypeId);

        if (query.Status is { } status)
            requests = requests.Where(r => r.Status == status);

        if (query.From is { } from)
            requests = requests.Where(r => r.EndDate >= from);

        if (query.To is { } to)
            requests = requests.Where(r => r.StartDate <= to);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var pattern = query.Search.ToLikePattern();
            requests = requests.Where(r =>
                EF.Functions.Like(r.Employee.FullName, pattern, QueryExtensions.LikeEscape) ||
                EF.Functions.Like(r.Employee.Email, pattern, QueryExtensions.LikeEscape));
        }

        var sorted = query.SortBy?.ToLowerInvariant() switch
        {
            "employee" => requests.SortBy(r => r.Employee.FullName, query.SortDesc),
            "department" => requests.SortBy(r => r.Employee.Department.Name, query.SortDesc),
            "leavetype" => requests.SortBy(r => r.LeaveType.Name, query.SortDesc),
            "startdate" => requests.SortBy(r => r.StartDate, query.SortDesc),
            "days" => requests.SortBy(r => r.Days, query.SortDesc),
            "status" => requests.SortBy(r => r.Status, query.SortDesc),
            _ => requests.OrderByDescending(r => r.CreatedAt)
        };

        return sorted
            .ThenByDescending(r => r.Id)
            .Select(r => new LeaveRequestDto(
                r.Id,
                r.EmployeeId,
                r.Employee.FullName,
                r.Employee.Department.Name,
                r.LeaveType.Name,
                r.StartDate,
                r.EndDate,
                r.Days,
                r.Reason,
                r.Status,
                r.RejectionReason,
                r.DecidedBy == null ? null : r.DecidedBy.FullName,
                r.DecidedAt,
                r.CreatedAt))
            .ToPagedAsync(query, ct);
    }
}