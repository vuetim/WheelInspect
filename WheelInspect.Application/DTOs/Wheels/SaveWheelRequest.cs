using System.ComponentModel.DataAnnotations;
using WheelInspect.Domain.Enums;

namespace WheelInspect.Application.DTOs.Wheels;

public sealed record SaveWheelRequest(
    [Required, MaxLength(100)] string Reference,
    Guid? VehicleId = null,
    [MaxLength(100)] string? SerialNumber = null,
    WheelPosition? Position = null,
    [MaxLength(100)] string? TireBrand = null,
    [MaxLength(100)] string? TireModel = null,
    [Range(1, 1000)] int? WidthMm = null,
    [Range(1, 100)] int? AspectRatio = null,
    decimal? RimDiameterInches = null,
    [MaxLength(15)] string? LoadIndex = null,
    [MaxLength(5)] string? SpeedRating = null,
    [MaxLength(40)] string? DotCode = null,
    TireSeason Season = TireSeason.Unknown,
    [MaxLength(100)] string? StorageLocation = null
);