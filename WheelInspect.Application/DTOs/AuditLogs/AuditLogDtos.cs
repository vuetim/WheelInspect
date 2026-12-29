using System.ComponentModel.DataAnnotations;

namespace WheelInspect.Application.DTOs.AuditLogs;

public sealed class AuditLogQuery
{
    [Range(1, 100_000)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 20;

    [MaxLength(50)]
    public string? EntityType { get; set; }

    public Guid? EntityId { get; set; }
    public Guid? ActorUserId { get; set; }
}

public sealed record AuditLogDto(
    Guid Id,
    Guid ActorUserId,
    string EntityType,
    Guid EntityId,
    string Action,
    string? Details,
    DateTimeOffset OccurredAtUtc);

public sealed record AuditLogPageDto(
    IReadOnlyList<AuditLogDto> Items,
    int Page,
    int PageSize,
    int TotalCount);