using System.ComponentModel.DataAnnotations;
using EmployeeLeaveManagement.Application.Common;
using EmployeeLeaveManagement.Domain.Enums;

namespace EmployeeLeaveManagement.Application.Employees;

public record EmployeeListDto(
    int Id, string FullName, string Email, string Department, string JobTitle,
    DateOnly HireDate, string? Manager, Role Role, bool IsActive);

public record EmployeeDetailsDto(
    int Id, string FullName, string Email, int DepartmentId, string Department, string JobTitle,
    DateOnly HireDate, int? ManagerId, string? Manager, Role Role, bool IsActive);

public record ManagerDto(int Id, string FullName);

public record UpdateEmployeeDto
{
    [Required, StringLength(150)] public required string FullName { get; init; }
    [Required, EmailAddress, StringLength(200)] public required string Email { get; init; }
    [Required, StringLength(100)] public required string JobTitle { get; init; }
    public required DateOnly HireDate { get; init; }
    public required int DepartmentId { get; init; }
    [EnumDataType(typeof(Role))] public required Role Role { get; init; }
    public int? ManagerId { get; init; }
}

public record CreateEmployeeDto : UpdateEmployeeDto
{
    [Required, StringLength(100, MinimumLength = 8)] public required string Password { get; init; }
}

public record EmployeeQuery : PageQuery
{
    public int? DepartmentId { get; init; }
    public Role? Role { get; init; }
    public bool? IsActive { get; init; }
    public int? ManagerId { get; init; }
}
