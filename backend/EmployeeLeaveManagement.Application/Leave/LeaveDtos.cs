using System.ComponentModel.DataAnnotations;
using EmployeeLeaveManagement.Application.Common;
using EmployeeLeaveManagement.Domain.Enums;

namespace EmployeeLeaveManagement.Application.Leave;

public record LeaveTypeDto(int Id, string Name, int DaysPerYear, bool IsActive);

public record SaveLeaveTypeDto(
    [Required, StringLength(100)] string Name,
    [Range(0, 366)] int DaysPerYear,
    bool IsActive = true);

public record LeaveBalanceDto(
    int LeaveTypeId, string LeaveType, int Year,
    int Allocated, int Used, int Pending, int Remaining);

public record LeaveRequestDto(
    int Id, int EmployeeId, string Employee, string Department, string LeaveType,
    DateOnly StartDate, DateOnly EndDate, int Days, string Reason, LeaveStatus Status,
    string? RejectionReason, string? DecidedBy, DateTime? DecidedAt, DateTime CreatedAt);

public record CreateLeaveRequestDto(
    int LeaveTypeId, DateOnly StartDate, DateOnly EndDate,
    [Required, StringLength(500)] string Reason);

public record RejectLeaveRequestDto(
    [Required, StringLength(500)] string Reason);

public record LeaveRequestQuery : PageQuery
{
    public int? EmployeeId { get; init; }
    public int? DepartmentId { get; init; }
    public int? LeaveTypeId { get; init; }
    public LeaveStatus? Status { get; init; }
    public DateOnly? From { get; init; }
    public DateOnly? To { get; init; }
}