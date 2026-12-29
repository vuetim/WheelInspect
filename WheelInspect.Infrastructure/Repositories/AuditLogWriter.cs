using WheelInspect.Application.Interfaces;
using WheelInspect.Infrastructure.Persistence;

namespace WheelInspect.Infrastructure.Repositories;

public sealed class AuditLogWriter(WheelInspectDbContext context)
    : IAuditLogWriter
{
    public void Add(
        Guid actorUserId,
        string entityType,
        Guid entityId,
        string action,
        string? details = null)
    {
        context.AuditLogs.Add(
            new AuditLog(actorUserId, entityType, entityId, action, details));
    }
}