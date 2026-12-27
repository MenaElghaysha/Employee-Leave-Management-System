namespace EmployeeLeaveManagement.Domain.Entities;
public class LeaveType
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public int DaysPerYear { get; set; }
    public bool IsActive { get; set; } = true;
}
