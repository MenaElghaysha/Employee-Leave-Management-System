using EmployeeLeaveManagement.Application.Common;
using EmployeeLeaveManagement.Application.Employees;
using EmployeeLeaveManagement.Application.Leave;
using EmployeeLeaveManagement.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeLeaveManagement.Api.Controllers;

[ApiController]
[Route("api/employees")]
public class EmployeesController(
    EmployeeService employees, LeaveBalanceService balances, ICurrentUser currentUser) : ControllerBase
{
    private const string ManagerOrAdministrator = $"{nameof(Role.Manager)},{nameof(Role.Administrator)}";

    [HttpGet]
    [Authorize(Roles = ManagerOrAdministrator)]
    public Task<PagedResult<EmployeeListDto>> List([FromQuery] EmployeeQuery query, CancellationToken ct) =>
        employees.ListAsync(query, ct);

    [HttpGet("me")]
    public Task<EmployeeDetailsDto> Me(CancellationToken ct) => employees.GetAsync(currentUser.EmployeeId, ct);

    [HttpGet("managers")]
    [Authorize(Roles = nameof(Role.Administrator))]
    public Task<List<ManagerDto>> Managers(CancellationToken ct) => employees.ListManagersAsync(ct);

    [HttpGet("{id:int}")]
    public Task<EmployeeDetailsDto> Get(int id, CancellationToken ct) => employees.GetAsync(id, ct);

    [HttpGet("{id:int}/leave-balances")]
    public async Task<List<LeaveBalanceDto>> LeaveBalances(int id, int? year, CancellationToken ct)
    {
        await employees.EnsureCanViewAsync(id, ct);
        return await balances.ListAsync(id, year, ct);
    }

    [HttpPost]
    [Authorize(Roles = nameof(Role.Administrator))]
    public async Task<IActionResult> Create(CreateEmployeeDto dto, CancellationToken ct)
    {
        var id = await employees.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(Get), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = nameof(Role.Administrator))]
    public async Task<IActionResult> Update(int id, UpdateEmployeeDto dto, CancellationToken ct)
    {
        await employees.UpdateAsync(id, dto, ct);
        return NoContent();
    }

    /// <summary>Deactivates the employee. Nothing is physically deleted.</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = nameof(Role.Administrator))]
    public async Task<IActionResult> Deactivate(int id, CancellationToken ct)
    {
        await employees.DeactivateAsync(id, ct);
        return NoContent();
    }

    [HttpPost("{id:int}/activate")]
    [Authorize(Roles = nameof(Role.Administrator))]
    public async Task<IActionResult> Activate(int id, CancellationToken ct)
    {
        await employees.ActivateAsync(id, ct);
        return NoContent();
    }
}
