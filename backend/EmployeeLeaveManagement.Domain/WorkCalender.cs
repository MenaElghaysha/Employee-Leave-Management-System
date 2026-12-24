using EmployeeLeaveManagement.Domain.Exception;

namespace EmployeeLeaveManagement.Domain;
public class WorkCalendar(params DayOfWeek[] weekendDays)
{
    public int CountWorkingDays(DateOnly start, DateOnly end)
    {
        if (end < start)
            throw new BusinessRuleException("The end date cannot be before the start date.");

        var days = 0;
        for (var number = start.DayNumber; number <= end.DayNumber; number++)
        {
            if (!weekendDays.Contains(DateOnly.FromDayNumber(number).DayOfWeek))
                days++;
        }
        return days;
    }
}
