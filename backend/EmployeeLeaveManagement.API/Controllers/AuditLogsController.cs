using EmployeeLeaveManagement.Application.Auditing;
using EmployeeLeaveManagement.Application.Common;
using EmployeeLeaveManagement.Domain;
using EmployeeLeaveManagement.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeLeaveManagement.Api.Controllers;

[ApiController]
[Route("api/audit-logs")]
[Authorize(Roles = nameof(Role.Administrator))]
public class AuditLogsController(AuditService audit) : ControllerBase
{
    [HttpGet]
    public Task<PagedResult<AuditLogDto>> List([FromQuery] AuditLogQuery query, CancellationToken ct) =>
        audit.ListAsync(query, ct);
}
