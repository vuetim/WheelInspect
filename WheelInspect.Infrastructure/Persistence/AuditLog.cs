using System.ComponentModel.DataAnnotations;

namespace WheelInspect.Infrastructure.Persistence;

public sealed class AuditLog
{
    public Guid Id { get; private set; }
    public Guid ActorUserId { get; private set; }
    public Guid EntityId { get; private set; }
    public DateTimeOffset OccurredAtUtc { get; private set; }

    [MaxLength(50)]
    public string EntityType { get; private set; } = null!;

    [MaxLength(50)]
    public string Action { get; private set; } = null!;

    [MaxLength(500)]
    public string? Details { get; private set; }

    private AuditLog()
    {
    }

    public AuditLog(
        Guid actorUserId,
        string entityType,
        Guid entityId,
        string action,
        string? details)
    {
        Id = Guid.NewGuid();
        ActorUserId = actorUserId;
        EntityType = entityType;
        EntityId = entityId;
        Action = action;
        Details = details;
        OccurredAtUtc = DateTimeOffset.UtcNow;
    }
}