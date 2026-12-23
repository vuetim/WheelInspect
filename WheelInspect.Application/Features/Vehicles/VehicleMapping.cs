using WheelInspect.Application.DTOs.Vehicles;
using WheelInspect.Domain.Entities;

namespace WheelInspect.Application.Features.Vehicles;

internal static class VehicleMapping
{
    public static VehicleDto ToDto(this Vehicle vehicle)
    {
        return new VehicleDto(
      vehicle.Id,
      vehicle.CustomerId,
      vehicle.Brand,
      vehicle.Model,
      vehicle.RegistrationNumber,
      vehicle.Vin,
      vehicle.ManufactureYear,
      vehicle.MileageKm,
      vehicle.RegistrationCountryCode);
    }
}