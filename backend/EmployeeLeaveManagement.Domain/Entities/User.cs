using EmployeeLeaveManagement.Domain.Enums;

namespace EmployeeLeaveManagement.Domain.Entities;
/// <summary>The login account of an employee. 
/// The login name is the employee's email.</summary>
public class User
{
    public int Id { get; set; }
    public string PasswordHash { get; set; } = "";
    public Role Role { get; set; }

    public int EmployeeId { get; set; }  // FK
    public Employee Employee { get; set; } = null!;
}

public class RefreshToken
{
    public int Id { get; set; }
    public required string TokenHash { get; set; }
    public DateTime ExpiresAt { get; set; }

    public int UserId { get; set; }      // FK
    public User User { get; set; } = null!;
}
