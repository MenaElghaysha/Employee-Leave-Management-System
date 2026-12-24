using EmployeeLeaveManagement.Domain.Enums;
using EmployeeLeaveManagement.Domain.Exception;

namespace EmployeeLeaveManagement.Domain.Entities;

public class LeaveRequest : IVersioned
{
    private LeaveRequest() { }

    public int Id { get; private set; }
    public DateOnly StartDate { get; private set; }
    public DateOnly EndDate { get; private set; }
    public int Days { get; private set; }
    public string Reason { get; private set; } = "";
    public LeaveStatus Status { get; private set; }
    public string? RejectionReason { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? DecidedAt { get; private set; }
    public Guid Version { get; set; }

    public int EmployeeId { get; private set; }   // FK
    public Employee Employee { get; private set; } = null!;

    public int LeaveTypeId { get; private set; }   // FK
    public LeaveType LeaveType { get; private set; } = null!;

    public int? DecidedById { get; private set; }  // FK
    public Employee? DecidedBy { get; private set; }

    /// <summary>Validates all leave rules and reserves the days on the balance.</summary>
    public static LeaveRequest Submit(
        LeaveBalance balance,
        DateOnly start, DateOnly end,
        string reason,
        WorkCalendar calendar,
        IEnumerable<LeaveRequest> existingRequests,
        DateTime now)
    {
        var days = calendar.CountWorkingDays(start, end);

        if (start.Year != balance.Year || end.Year != balance.Year)
            throw new BusinessRuleException("A request cannot span two years. Please submit one request per year.");

        if (days == 0)
            throw new BusinessRuleException("The selected dates contain no working days.");

        if (existingRequests.Any(r => r.BlocksDates(start, end)))
            throw new ConflictException("The requested dates overlap with an existing leave request.");

        balance.Reserve(days);

        return new LeaveRequest
        {
            EmployeeId = balance.EmployeeId,
            LeaveTypeId = balance.LeaveTypeId,
            StartDate = start,
            EndDate = end,
            Days = days,
            Reason = reason,
            Status = LeaveStatus.Pending,
            CreatedAt = now
        };
    }

    public void Approve(LeaveBalance balance, int decidedById, DateTime now)
    {
        EnsurePending();
        balance.ConfirmReserved(Days);
        Status = LeaveStatus.Approved;
        DecidedById = decidedById;
        DecidedAt = now;
    }

    public void Reject(LeaveBalance balance, int decidedById, string reason, DateTime now)
    {
        EnsurePending();
        if (string.IsNullOrWhiteSpace(reason))
            throw new BusinessRuleException("A rejection reason is required.");

        balance.ReleaseReserved(Days);
        Status = LeaveStatus.Rejected;
        RejectionReason = reason.Trim();
        DecidedById = decidedById;
        DecidedAt = now;
    }

    public void Cancel(LeaveBalance balance)
    {
        EnsurePending();
        balance.ReleaseReserved(Days);
        Status = LeaveStatus.Cancelled;
    }

    private bool BlocksDates(DateOnly start, DateOnly end) =>
        Status is LeaveStatus.Pending or LeaveStatus.Approved && StartDate <= end && EndDate >= start;

    private void EnsurePending()
    {
        if (Status != LeaveStatus.Pending)
            throw new ConflictException($"This request is already {Status.ToString().ToLowerInvariant()}.");
    }
}
