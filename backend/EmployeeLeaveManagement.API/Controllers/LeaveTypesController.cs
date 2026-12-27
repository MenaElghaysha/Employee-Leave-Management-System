using EmployeeLeaveManagement.Application.Leave;
using EmployeeLeaveManagement.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeLeaveManagement.Api.Controllers;

[ApiController]
[Route("api/leave-types")]
public class LeaveTypesController(LeaveTypeService leaveTypes) : ControllerBase
{
    [HttpGet]
    public Task<List<LeaveTypeDto>> List(CancellationToken ct) => leaveTypes.ListAsync(ct);

    [HttpPost]
    [Authorize(Roles = nameof(Role.Administrator))]
    public async Task<IActionResult> Create(SaveLeaveTypeDto dto, CancellationToken ct)
    {
        var id = await leaveTypes.CreateAsync(dto, ct);
        return Created($"/api/leave-types/{id}", new { id });
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = nameof(Role.Administrator))]
    public async Task<IActionResult> Update(int id, SaveLeaveTypeDto dto, CancellationToken ct)
    {
        await leaveTypes.UpdateAsync(id, dto, ct);
        return NoContent();
    }
}
