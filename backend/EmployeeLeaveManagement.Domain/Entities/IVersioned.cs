namespace EmployeeLeaveManagement.Domain.Entities;

public interface IVersioned
{
    Guid Version { get; set; }
}
