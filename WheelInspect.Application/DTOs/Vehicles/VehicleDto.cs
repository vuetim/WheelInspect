namespace WheelInspect.Application.DTOs.Vehicles;

public sealed record VehicleDto(
    Guid Id,
    Guid CustomerId,
    string Brand,
    string Model,
    string RegistrationNumber,
    string? Vin,
    int? ManufactureYear,
    int? MileageKm,
    string? RegistrationCountryCode
);