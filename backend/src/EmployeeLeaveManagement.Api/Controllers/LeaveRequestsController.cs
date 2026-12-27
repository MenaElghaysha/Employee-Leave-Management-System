using EmployeeLeaveManagement.Application.Common;
using EmployeeLeaveManagement.Application.Leave;
using EmployeeLeaveManagement.Domain.Enums;
using EmployeeLeaveManagement.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeLeaveManagement.Api.Controllers;

[ApiController]
[Route("api/leave-requests")]
public class LeaveRequestsController(LeaveRequestService leaveRequests, WorkCalendar calendar) : ControllerBase
{
    private const string ManagerOrAdministrator = $"{nameof(Role.Manager)},{nameof(Role.Administrator)}";

    [HttpGet]
    [Authorize(Roles = ManagerOrAdministrator)]
    public Task<PagedResult<LeaveRequestDto>> List([FromQuery] LeaveRequestQuery query, CancellationToken ct) =>
        leaveRequests.ListAsync(query, ct);

    [HttpGet("mine")]
    public Task<PagedResult<LeaveRequestDto>> Mine([FromQuery] LeaveRequestQuery query, CancellationToken ct) =>
        leaveRequests.ListMineAsync(query, ct);

    /// <summary>Lets the form show the number of days before the request is sent.</summary>
    [HttpGet("working-days")]
    public object WorkingDays(DateOnly start, DateOnly end) => new { Days = calendar.CountWorkingDays(start, end) };

    [HttpPost]
    public async Task<IActionResult> Submit(CreateLeaveRequestDto dto, CancellationToken ct)
    {
        var id = await leaveRequests.SubmitAsync(dto, ct);
        return Created($"/api/leave-requests/{id}", new { id });
    }

    [HttpPost("{id:int}/approve")]
    [Authorize(Roles = ManagerOrAdministrator)]
    public async Task<IActionResult> Approve(int id, CancellationToken ct)
    {
        await leaveRequests.ApproveAsync(id, ct);
        return NoContent();
    }

    [HttpPost("{id:int}/reject")]
    [Authorize(Roles = ManagerOrAdministrator)]
    public async Task<IActionResult> Reject(int id, RejectLeaveRequestDto dto, CancellationToken ct)
    {
        await leaveRequests.RejectAsync(id, dto, ct);
        return NoContent();
    }

    [HttpPost("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id, CancellationToken ct)
    {
        await leaveRequests.CancelAsync(id, ct);
        return NoContent();
    }
}
