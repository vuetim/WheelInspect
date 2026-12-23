using System.ComponentModel.DataAnnotations;

namespace WheelInspect.Application.DTOs.Vehicles;

public sealed record CreateVehicleRequest(
    Guid CustomerId,
    [Required, MaxLength(100)] string Brand,
    [Required, MaxLength(100)] string Model,
    [Required, MaxLength(30)] string RegistrationNumber,
    [MaxLength(17)] string? Vin,
    int? ManufactureYear = null,
    [Range(0, int.MaxValue)] int? MileageKm = null,
    [MaxLength(2)] string? RegistrationCountryCode = null
);