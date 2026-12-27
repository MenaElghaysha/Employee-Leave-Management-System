using System.ComponentModel.DataAnnotations;

using Microsoft.EntityFrameworkCore;
using EmployeeLeaveManagement.Domain.Entities;
using EmployeeLeaveManagement.Domain.Exceptions;
using EmployeeLeaveManagement.Application.Auditing;
using EmployeeLeaveManagement.Application.Common;

namespace EmployeeLeaveManagement.Application.Departments;

public record DepartmentDto(int Id, string Name, int EmployeeCount);

public record SaveDepartmentDto([Required, StringLength(100)] string Name);

public class DepartmentService(IAppDbContext db, AuditService audit)
{
    public Task<List<DepartmentDto>> ListAsync(CancellationToken ct) =>
        db.Departments
            .OrderBy(d => d.Name)
            .Select(d => new DepartmentDto(d.Id, d.Name, db.Employees.Count(e => e.DepartmentId == d.Id)))
            .ToListAsync(ct);

    public async Task<int> CreateAsync(SaveDepartmentDto dto, CancellationToken ct)
    {
        await EnsureNameIsFreeAsync(dto.Name, null, ct);

        await using var transaction = await db.BeginTransactionAsync(ct);
        var department = new Department { Name = dto.Name.Trim() };
        db.Departments.Add(department);
        await db.SaveChangesAsync(ct);

        audit.Record("Department created", nameof(Department), department.Id, department.Name);
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return department.Id;
    }

    public async Task UpdateAsync(int id, SaveDepartmentDto dto, CancellationToken ct)
    {
        var department = await FindAsync(id, ct);
        await EnsureNameIsFreeAsync(dto.Name, id, ct);

        department.Name = dto.Name.Trim();
        audit.Record("Department updated", nameof(Department), id, department.Name);
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var department = await FindAsync(id, ct);
        if (await db.Employees.AnyAsync(e => e.DepartmentId == id, ct))
            throw new ConflictException("This department still has employees. Move them to another department first.");

        db.Departments.Remove(department);
        audit.Record("Department deleted", nameof(Department), id, department.Name);
        await db.SaveChangesAsync(ct);
    }

    private async Task<Department> FindAsync(int id, CancellationToken ct) =>
        await db.Departments.FindAsync([id], ct) ?? throw new NotFoundException("Department");

    private async Task EnsureNameIsFreeAsync(string name, int? exceptId, CancellationToken ct)
    {
        var lowered = name.Trim().ToLower();
        if (await db.Departments.AnyAsync(d => d.Name.ToLower() == lowered && d.Id != exceptId, ct))
            throw new ConflictException("A department with this name already exists.");
    }
}
