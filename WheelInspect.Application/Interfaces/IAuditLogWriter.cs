namespace WheelInspect.Application.Interfaces;

public interface IAuditLogWriter
{
    void Add(
        Guid actorUserId,
        string entityType,
        Guid entityId,
        string action,
        string? details = null);
}