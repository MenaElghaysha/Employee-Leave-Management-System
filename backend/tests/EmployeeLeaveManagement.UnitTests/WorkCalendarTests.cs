using EmployeeLeaveManagement.Domain;

namespace EmployeeLeaveManagement.UnitTests;

public class WorkCalendarTests
{
    private static readonly DateOnly Thursday = new(2026, 9, 10);

    [Theory]
    [InlineData(0, 1)] // Thursday only
    [InlineData(2, 1)] // Thursday to Saturday
    [InlineData(4, 3)] // Thursday to Monday
    [InlineData(6, 5)] // a full week
    public void Weekend_days_are_not_counted(int daysToAdd, int expected)
    {
        var calendar = new WorkCalendar(DayOfWeek.Friday, DayOfWeek.Saturday);
        Assert.Equal(expected, calendar.CountWorkingDays(Thursday, Thursday.AddDays(daysToAdd)));
    }

    [Fact]
    public void Weekend_days_are_configurable()
    {
        var calendar = new WorkCalendar(DayOfWeek.Saturday, DayOfWeek.Sunday);
        Assert.Equal(2, calendar.CountWorkingDays(Thursday, Thursday.AddDays(3)));
    }
}
