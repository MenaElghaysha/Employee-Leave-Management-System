using EmployeeLeaveManagement.Application.Common;
using EmployeeLeaveManagement.Application.Leave;
using Microsoft.EntityFrameworkCore;
using EmployeeLeaveManagement.Domain.Enums;

namespace EmployeeLeaveManagement.Application.Dashboard;

public record EmployeeDashboardDto(
    IReadOnlyList<LeaveBalanceDto> Balances, int PendingRequests, int ApprovedThisYear, int RejectedRequests);

public record ManagerDashboardDto(
    int TeamMembers, int PendingRequests, int ApprovedThisMonth, int EmployeesCurrentlyAway);

public record AdministratorDashboardDto(
    int TotalEmployees, int ActiveEmployees, int Departments, int PendingLeaveRequests, int ApprovedThisMonth);

/// <summary>Everyone gets their own section. Managers and administrators get one more for their role.</summary>
public record DashboardDto(
    EmployeeDashboardDto Personal, ManagerDashboardDto? Team, AdministratorDashboardDto? System);

public class DashboardService(
    IAppDbContext db, ICurrentUser currentUser, LeaveBalanceService balances, TimeProvider clock)
{
    public async Task<DashboardDto> GetAsync(CancellationToken ct) => new(
        await GetPersonalAsync(ct),
        currentUser.Role == Role.Manager ? await GetTeamAsync(ct) : null,
        currentUser.Role == Role.Administrator ? await GetSystemAsync(ct) : null);

    private DateTime Now => clock.GetUtcNow().UtcDateTime;
    private DateTime MonthStart => new(Now.Year, Now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
    private DateTime YearStart => new(Now.Year, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    private async Task<EmployeeDashboardDto> GetPersonalAsync(CancellationToken ct)
    {
        var mine = db.LeaveRequests.Where(r => r.EmployeeId == currentUser.EmployeeId);
        var yearStart = YearStart;

        return new EmployeeDashboardDto(
            await balances.ListAsync(currentUser.EmployeeId, null, ct),
            await mine.CountAsync(r => r.Status == LeaveStatus.Pending, ct),
            await mine.CountAsync(r => r.Status == LeaveStatus.Approved && r.DecidedAt >= yearStart, ct),
            await mine.CountAsync(r => r.Status == LeaveStatus.Rejected, ct));
    }

    private async Task<ManagerDashboardDto> GetTeamAsync(CancellationToken ct)
    {
        var team = db.LeaveRequests.Where(r => r.Employee.ManagerId == currentUser.EmployeeId);
        var monthStart = MonthStart;
        var today = DateOnly.FromDateTime(Now);

        return new ManagerDashboardDto(
            await db.Employees.CountAsync(e => e.ManagerId == currentUser.EmployeeId && e.IsActive, ct),
            await team.CountAsync(r => r.Status == LeaveStatus.Pending, ct),
            await team.CountAsync(r => r.Status == LeaveStatus.Approved && r.DecidedAt >= monthStart, ct),
            await team.CountAsync(r =>
                r.Status == LeaveStatus.Approved && r.Employee.IsActive && r.StartDate <= today && r.EndDate >= today, ct));
    }

    private async Task<AdministratorDashboardDto> GetSystemAsync(CancellationToken ct)
    {
        var monthStart = MonthStart;

        return new AdministratorDashboardDto(
            await db.Employees.CountAsync(ct),
            await db.Employees.CountAsync(e => e.IsActive, ct),
            await db.Departments.CountAsync(ct),
            await db.LeaveRequests.CountAsync(r => r.Status == LeaveStatus.Pending, ct),
            await db.LeaveRequests.CountAsync(r => r.Status == LeaveStatus.Approved && r.DecidedAt >= monthStart, ct));
    }
}
