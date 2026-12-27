using EmployeeLeaveManagement.Application.Departments;
using EmployeeLeaveManagement.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeLeaveManagement.Api.Controllers;

[ApiController]
[Route("api/departments")]
public class DepartmentsController(DepartmentService departments) : ControllerBase
{
    [HttpGet]
    public Task<List<DepartmentDto>> List(CancellationToken ct) => departments.ListAsync(ct);

    [HttpPost]
    [Authorize(Roles = nameof(Role.Administrator))]
    public async Task<IActionResult> Create(SaveDepartmentDto dto, CancellationToken ct)
    {
        var id = await departments.CreateAsync(dto, ct);
        return Created($"/api/departments/{id}", new { id });
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = nameof(Role.Administrator))]
    public async Task<IActionResult> Update(int id, SaveDepartmentDto dto, CancellationToken ct)
    {
        await departments.UpdateAsync(id, dto, ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = nameof(Role.Administrator))]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await departments.DeleteAsync(id, ct);
        return NoContent();
    }
}
