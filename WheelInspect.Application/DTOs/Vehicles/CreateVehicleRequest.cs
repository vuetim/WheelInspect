using System.ComponentModel.DataAnnotations;

namespace WheelInspect.Application.DTOs.Vehicles;

public sealed record CreateVehicleRequest(
    Guid CustomerId,
    [Required, MaxLength(100)] string Brand,
    [Required, MaxLength(100)] string Model,
    [Required, MaxLength(30)] string RegistrationNumber,
    [MaxLength(17)] string? Vin
);