using EmployeeLeaveManagement.Domain.Exception;

namespace EmployeeLeaveManagement.Domain.Entities;
/// <summary>
/// Yearly balance of one employee for one leave type.
/// Submitting reserves days as pending. Only approval turns them into used days.
/// </summary>
public class LeaveBalance : IVersioned
{
    private LeaveBalance() { }

    public LeaveBalance(int employeeId, int leaveTypeId, int year, int allocated)
    {
        EmployeeId = employeeId;
        LeaveTypeId = leaveTypeId;
        Year = year;
        Allocated = allocated;
    }

    public int Id { get; private set; }
    public int EmployeeId { get; private set; }
    public int LeaveTypeId { get; private set; }
    public int Year { get; private set; }
    public int Allocated { get; private set; }
    public int Used { get; private set; }
    public int Pending { get; private set; }
    public Guid Version { get; set; }

    public int Remaining => Allocated - Used - Pending;

    public void Reserve(int days)
    {
        if (days > Remaining)
            throw new BusinessRuleException($"Insufficient leave balance: {days} day(s) requested, {Remaining} available.");
        Pending += days;
    }

    public void ConfirmReserved(int days)
    {
        Pending -= days;
        Used += days;
    }

    public void ReleaseReserved(int days) => Pending -= days;   // if a request is canceled or rejected


    public void ChangeAllocation(int days)
    {
        if (days < Used + Pending)
            throw new ConflictException($"Some employees already used or requested more than {days} day(s) this year.");
        Allocated = days;
    }
}
