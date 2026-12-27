namespace EmployeeLeaveManagement.Domain.Entities;
public class AuditLog
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public required string UserName { get; set; }
    public required string Action { get; set; }
    public required string Entity { get; set; }
    public int EntityId { get; set; }
    public string? Details { get; set; }
    public DateTime Date { get; set; }
}
