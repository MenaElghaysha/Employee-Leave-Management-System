namespace EmployeeLeaveManagement.Domain.Entities;
public class Employee
{
    public int Id { get; set; }
    public required string FullName { get; set; }
    public required string Email { get; set; }
    public required string JobTitle { get; set; }
    public DateOnly HireDate { get; set; }

    /// <summary>Employees are never deleted, only deactivated, so their history stays available.</summary>
    public bool IsActive { get; set; } = true;

    public int DepartmentId { get; set; }   // FK
    public Department Department { get; set; } = null!;

    public int? ManagerId { get; set; }    // FK
    public Employee? Manager { get; set; }   

    public User User { get; set; } = null!;
}
