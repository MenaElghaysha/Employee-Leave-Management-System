using EmployeeLeaveManagement.Application.Auditing;
using EmployeeLeaveManagement.Application.Common;
using EmployeeLeaveManagement.Domain.Entities;
using EmployeeLeaveManagement.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagement.Application.Leave;

public class LeaveTypeService(IAppDbContext db, AuditService audit, TimeProvider clock)
{
    public Task<List<LeaveTypeDto>> ListAsync(CancellationToken ct) =>
        db.LeaveTypes
            .OrderBy(t => t.Name)
            .Select(t => new LeaveTypeDto(t.Id, t.Name, t.DaysPerYear, t.IsActive))
            .ToListAsync(ct);

    public async Task<int> CreateAsync(SaveLeaveTypeDto dto, CancellationToken ct)
    {
        await EnsureNameIsFreeAsync(dto.Name, null, ct);

        await using var transaction = await db.BeginTransactionAsync(ct);
        var leaveType = new LeaveType
        {
            Name = dto.Name.Trim(),
            DaysPerYear = dto.DaysPerYear,
            IsActive = dto.IsActive
        };
        db.LeaveTypes.Add(leaveType);
        await db.SaveChangesAsync(ct);

        audit.Record("Leave type created", nameof(LeaveType), leaveType.Id, leaveType.Name);
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return leaveType.Id;
    }

    /// <summary>
    /// A new yearly allowance also applies to balances already opened for this year or later.
    /// </summary>
    public async Task UpdateAsync(int id, SaveLeaveTypeDto dto, CancellationToken ct)
    {
        var leaveType = await db.LeaveTypes.FindAsync([id], ct)
            ?? throw new NotFoundException("Leave type");

        await EnsureNameIsFreeAsync(dto.Name, id, ct);

        if (leaveType.DaysPerYear != dto.DaysPerYear)
        {
            var year = clock.GetUtcNow().Year;
            var balances = await db.LeaveBalances
                .Where(b => b.LeaveTypeId == id && b.Year >= year)
                .ToListAsync(ct);

            balances.ForEach(b => b.ChangeAllocation(dto.DaysPerYear));
        }

        leaveType.Name = dto.Name.Trim();
        leaveType.DaysPerYear = dto.DaysPerYear;
        leaveType.IsActive = dto.IsActive;

        audit.Record("Leave type updated", nameof(LeaveType), id, leaveType.Name);
        await db.SaveChangesAsync(ct);
    }

    private async Task EnsureNameIsFreeAsync(string name, int? exceptId, CancellationToken ct)
    {
        var lowered = name.Trim().ToLower();
        if (await db.LeaveTypes.AnyAsync(
                t => t.Name.ToLower() == lowered && t.Id != exceptId, ct))
        {
            throw new ConflictException("A leave type with this name already exists.");
        }
    }
}