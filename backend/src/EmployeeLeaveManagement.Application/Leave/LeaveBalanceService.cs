using EmployeeLeaveManagement.Application.Common;
using EmployeeLeaveManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagement.Application.Leave;

/// <summary>
/// A balance row is opened on the first request of the year.
/// Until then the employee simply has the full yearly allowance of the leave type.
/// </summary>
public class LeaveBalanceService(IAppDbContext db, TimeProvider clock)
{
    public async Task<List<LeaveBalanceDto>> ListAsync(int employeeId, int? year, CancellationToken ct)
    {
        var balanceYear = year ?? clock.GetUtcNow().Year;

        var balances = await db.LeaveBalances.AsNoTracking()
            .Where(b => b.EmployeeId == employeeId && b.Year == balanceYear)
            .ToDictionaryAsync(b => b.LeaveTypeId, ct);

        var leaveTypes = await db.LeaveTypes.AsNoTracking()
            .OrderBy(t => t.Name)
            .ToListAsync(ct);

        return leaveTypes
            .Where(t => t.IsActive || balances.ContainsKey(t.Id))
            .Select(t =>
            {
                var balance = balances.GetValueOrDefault(t.Id)
                    ?? new LeaveBalance(employeeId, t.Id, balanceYear, t.DaysPerYear);

                return new LeaveBalanceDto(
                    t.Id, t.Name, balanceYear,
                    balance.Allocated, balance.Used, balance.Pending, balance.Remaining);
            })
            .ToList();
    }

    public async Task<LeaveBalance> GetOrOpenAsync(
        int employeeId, LeaveType leaveType, int year, CancellationToken ct)
    {
        var balance = await db.LeaveBalances.SingleOrDefaultAsync(
            b => b.EmployeeId == employeeId
              && b.LeaveTypeId == leaveType.Id
              && b.Year == year, ct);

        if (balance is null)
        {
            balance = new LeaveBalance(employeeId, leaveType.Id, year, leaveType.DaysPerYear);
            db.LeaveBalances.Add(balance);
        }

        return balance;
    }

    public Task<LeaveBalance> GetForAsync(LeaveRequest request, CancellationToken ct) =>
        db.LeaveBalances.SingleAsync(
            b => b.EmployeeId == request.EmployeeId
              && b.LeaveTypeId == request.LeaveTypeId
              && b.Year == request.StartDate.Year, ct);
}