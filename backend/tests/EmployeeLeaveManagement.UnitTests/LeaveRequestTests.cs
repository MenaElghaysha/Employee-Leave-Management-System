using EmployeeLeaveManagement.Domain;
using EmployeeLeaveManagement.Domain.Entities;

namespace EmployeeLeaveManagement.UnitTests;

public class LeaveRequestTests
{
    private const int ManagerId = 99;
    private static readonly DateTime Now = new(2026, 9, 1, 10, 30, 0, DateTimeKind.Utc);
    private static readonly WorkCalendar Calendar = new(DayOfWeek.Friday, DayOfWeek.Saturday);

    private static LeaveBalance Balance(int allocated = 21) => new(employeeId: 1, leaveTypeId: 1, year: 2026, allocated);

    private static LeaveRequest Submit(
        LeaveBalance balance, DateOnly start, DateOnly end, params LeaveRequest[] existing) =>
        LeaveRequest.Submit(balance, start, end, "Family vacation", Calendar, existing, Now);

    private static DateOnly Sep(int day) => new(2026, 9, day);

    // Date validation

    [Fact]
    public void Submit_fails_when_end_date_is_before_start_date()
    {
        var error = Assert.Throws<BusinessRuleException>(() => Submit(Balance(), Sep(14), Sep(10)));
        Assert.Equal("The end date cannot be before the start date.", error.Message);
    }

    [Fact]
    public void Submit_fails_when_dates_contain_only_weekend_days() =>
        Assert.Throws<BusinessRuleException>(() => Submit(Balance(), Sep(11), Sep(12)));

    [Fact]
    public void Submit_fails_when_request_spans_two_years() =>
        Assert.Throws<BusinessRuleException>(
            () => Submit(Balance(), new DateOnly(2026, 12, 30), new DateOnly(2027, 1, 2)));

    // Balance

    [Fact]
    public void Submit_reserves_days_as_pending_without_using_them()
    {
        var balance = Balance(21);

        var request = Submit(balance, Sep(6), Sep(10));

        Assert.Equal(LeaveStatus.Pending, request.Status);
        Assert.Equal(5, request.Days);
        Assert.Equal((0, 5, 16), (balance.Used, balance.Pending, balance.Remaining));
    }

    [Fact]
    public void Submit_fails_when_seven_days_are_requested_but_five_are_available()
    {
        var balance = Balance(5);

        Assert.Throws<BusinessRuleException>(() => Submit(balance, Sep(6), Sep(14)));
        Assert.Equal((0, 0, 5), (balance.Used, balance.Pending, balance.Remaining));
    }

    [Fact]
    public void Submit_counts_pending_days_as_unavailable()
    {
        var balance = Balance(5);
        var first = Submit(balance, Sep(6), Sep(8));

        Assert.Throws<BusinessRuleException>(() => Submit(balance, Sep(13), Sep(15), first));
    }

    // Overlap

    [Theory]
    [InlineData(12, 18)] // starts inside
    [InlineData(7, 10)]  // ends on the first day
    [InlineData(15, 20)] // starts on the last day
    [InlineData(13, 14)] // fully inside
    [InlineData(6, 20)]  // fully around
    public void Submit_fails_when_dates_overlap_an_open_request(int start, int end)
    {
        var balance = Balance();
        var existing = Submit(balance, Sep(10), Sep(15));

        var error = Assert.Throws<ConflictException>(() => Submit(balance, Sep(start), Sep(end), existing));
        Assert.Equal("The requested dates overlap with an existing leave request.", error.Message);
    }

    [Fact]
    public void Submit_allows_adjacent_dates()
    {
        var balance = Balance();
        var existing = Submit(balance, Sep(10), Sep(15));

        Assert.Equal(LeaveStatus.Pending, Submit(balance, Sep(16), Sep(17), existing).Status);
    }

    [Fact]
    public void Submit_ignores_cancelled_and_rejected_requests()
    {
        var balance = Balance();
        var cancelled = Submit(balance, Sep(6), Sep(7));
        cancelled.Cancel(balance);
        var rejected = Submit(balance, Sep(6), Sep(7));
        rejected.Reject(balance, ManagerId, "Busy period", Now);

        Assert.Equal(LeaveStatus.Pending, Submit(balance, Sep(6), Sep(7), cancelled, rejected).Status);
    }

    // Approval, rejection and cancellation

    [Fact]
    public void Approve_moves_days_from_pending_to_used()
    {
        var balance = Balance(21);
        var request = Submit(balance, Sep(6), Sep(10));

        request.Approve(balance, ManagerId, Now);

        Assert.Equal(LeaveStatus.Approved, request.Status);
        Assert.Equal(ManagerId, request.DecidedById);
        Assert.Equal((5, 0, 16), (balance.Used, balance.Pending, balance.Remaining));
    }

    [Fact]
    public void Approve_fails_when_request_was_already_approved()
    {
        var balance = Balance(21);
        var request = Submit(balance, Sep(6), Sep(10));
        request.Approve(balance, ManagerId, Now);

        Assert.Throws<ConflictException>(() => request.Approve(balance, ManagerId, Now));
        Assert.Equal(5, balance.Used);
    }

    [Fact]
    public void Reject_saves_the_reason_and_returns_the_days()
    {
        var balance = Balance(21);
        var request = Submit(balance, Sep(6), Sep(10));

        request.Reject(balance, ManagerId, "Insufficient team coverage during this period.", Now);

        Assert.Equal(LeaveStatus.Rejected, request.Status);
        Assert.Equal("Insufficient team coverage during this period.", request.RejectionReason);
        Assert.Equal((0, 0, 21), (balance.Used, balance.Pending, balance.Remaining));
    }

    [Fact]
    public void Reject_fails_without_a_reason()
    {
        var balance = Balance();
        var request = Submit(balance, Sep(6), Sep(10));

        Assert.Throws<BusinessRuleException>(() => request.Reject(balance, ManagerId, " ", Now));
        Assert.Equal(LeaveStatus.Pending, request.Status);
    }

    [Fact]
    public void Cancel_returns_the_days()
    {
        var balance = Balance(21);
        var request = Submit(balance, Sep(6), Sep(10));

        request.Cancel(balance);

        Assert.Equal(LeaveStatus.Cancelled, request.Status);
        Assert.Equal(21, balance.Remaining);
    }
}
