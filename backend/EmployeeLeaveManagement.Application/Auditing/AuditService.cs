using EmployeeLeaveManagement.Domain.Entities;
using EmployeeLeaveManagement.Application.Common;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagement.Application.Auditing;

public record AuditLogDto(
    int Id, string UserName, string Action, string Entity, int EntityId, string? Details, DateTime Date);

public record AuditLogQuery : PageQuery
{
    public string? Entity { get; init; }
}

public class AuditService(IAppDbContext db, ICurrentUser currentUser, TimeProvider clock)
{
    /// <summary>Adds an entry to the current unit of work. It is saved together with the change it describes.</summary>
    public void Record(string action, string entity, int entityId, string? details = null) =>
        db.AuditLogs.Add(new AuditLog
        {
            UserId = currentUser.UserId,
            UserName = currentUser.Name,
            Action = action,
            Entity = entity,
            EntityId = entityId,
            Details = details,
            Date = clock.GetUtcNow().UtcDateTime
        });

    public Task<PagedResult<AuditLogDto>> ListAsync(AuditLogQuery query, CancellationToken ct)
    {
        var logs = db.AuditLogs.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Entity))
            logs = logs.Where(a => a.Entity == query.Entity);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var pattern = query.Search.ToLikePattern();
            logs = logs.Where(a =>
                EF.Functions.Like(a.UserName, pattern, QueryExtensions.LikeEscape) ||
                EF.Functions.Like(a.Action, pattern, QueryExtensions.LikeEscape));
        }

        var sorted = query.SortBy?.ToLowerInvariant() switch
        {
            "username" => logs.SortBy(a => a.UserName, query.SortDesc),
            "action" => logs.SortBy(a => a.Action, query.SortDesc),
            "date" => logs.SortBy(a => a.Date, query.SortDesc),
            _ => logs.OrderByDescending(a => a.Date)
        };

        return sorted.ThenByDescending(a => a.Id)
            .Select(a => new AuditLogDto(a.Id, a.UserName, a.Action, a.Entity, a.EntityId, a.Details, a.Date))
            .ToPagedAsync(query, ct);
    }
}
