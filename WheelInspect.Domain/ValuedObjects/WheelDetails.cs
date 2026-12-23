using WheelInspect.Domain.Enums;

namespace WheelInspect.Domain.ValuedObjects;

public sealed record WheelDetails(
    string Reference,
    Guid? VehicleId = null,
    string? SerialNumber = null,
    WheelPosition? Position = null,
    string? TireBrand = null,
    string? TireModel = null,
    int? WidthMm = null,
    int? AspectRatio = null,
    decimal? RimDiameterInches = null,
    string? LoadIndex = null,
    string? SpeedRating = null,
    string? DotCode = null,
    TireSeason Season = TireSeason.Unknown,
    string? StorageLocation = null
);