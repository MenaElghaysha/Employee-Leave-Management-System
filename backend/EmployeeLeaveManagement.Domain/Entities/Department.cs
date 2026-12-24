namespace EmployeeLeaveManagement.Domain.Entities;

public class Department
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<Employee> Employees { get; set; }
        = new List<Employee>();
}