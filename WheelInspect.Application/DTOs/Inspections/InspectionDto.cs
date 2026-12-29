using WheelInspect.Domain.Enums;

namespace WheelInspect.Application.DTOs.Inspections;

public sealed record InspectionDto(
    Guid Id,
    Guid WheelId,
    InspectionStatus Status,
    string? Notes,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt,
    DateTimeOffset? AnalyzedAt,
    DateTimeOffset? ReviewedAt,
    Guid? ReviewedByUserId,
InspectionOutcome? Outcome);