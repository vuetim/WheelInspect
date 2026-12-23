using WheelInspect.Domain.Enums;

namespace WheelInspect.Application.DTOs.Wheels;

public sealed record WheelDto(
    Guid Id,
    Guid? VehicleId,
    string Reference,
    string? SerialNumber,
    WheelPosition? Position,
    string? TireBrand,
    string? TireModel,
    int? WidthMm,
    int? AspectRatio,
    decimal? RimDiameterInches,
    string? LoadIndex,
    string? SpeedRating,
    string? DotCode,
    TireSeason Season,
    string? StorageLocation,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt
);