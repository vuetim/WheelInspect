using WheelInspect.Application.DTOs.Wheels;
using WheelInspect.Domain.Entities;
using WheelInspect.Domain.ValuedObjects;

namespace WheelInspect.Application.Features.Wheels;

internal static class WheelMapping
{
    public static WheelDto ToDto(this Wheel wheel)
    {
        return new WheelDto(
            wheel.Id,
            wheel.VehicleId,
            wheel.Reference,
            wheel.SerialNumber,
            wheel.Position,
            wheel.TireBrand,
            wheel.TireModel,
            wheel.WidthMm,
            wheel.AspectRatio,
            wheel.RimDiameterInches,
            wheel.LoadIndex,
            wheel.SpeedRating,
            wheel.DotCode,
            wheel.Season,
            wheel.StorageLocation,
            wheel.CreatedAt,
            wheel.UpdatedAt);
    }

    public static WheelDetails ToDomainDetails(
        this SaveWheelRequest request)
    {
        return new WheelDetails(
            request.Reference,
            request.VehicleId,
            request.SerialNumber,
            request.Position,
            request.TireBrand,
            request.TireModel,
            request.WidthMm,
            request.AspectRatio,
            request.RimDiameterInches,
            request.LoadIndex,
            request.SpeedRating,
            request.DotCode,
            request.Season,
            request.StorageLocation);
    }
}