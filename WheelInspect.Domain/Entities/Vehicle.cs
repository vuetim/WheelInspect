using WheelInspect.Domain.Exceptions;

namespace WheelInspect.Domain.Entities;

public sealed class Vehicle : Entity
{
    public Guid CustomerId { get; private set; }

    public string Brand { get; private set; } = null!;
    public string Model { get; private set; } = null!;
    public string RegistrationNumber { get; private set; } = null!;
    public string? Vin { get; private set; }

    public int? ManufactureYear { get; private set; }
    public int? MileageKm { get; private set; }
    public string? RegistrationCountryCode { get; private set; }

    private Vehicle()
    {
    }

    public Vehicle(
        Guid customerId,
        string brand,
        string model,
        string registrationNumber,
        string? vin,
        int? manufactureYear = null,
        int? mileageKm = null,
        string? registrationCountryCode = null)
    {
        if (customerId == Guid.Empty)
            throw new DomainException("Customer is required.");

        CustomerId = customerId;

        UpdateDetails(brand, model, registrationNumber, vin);

        UpdateSpecifications(
            manufactureYear,
            mileageKm,
            registrationCountryCode);

        UpdatedAt = null;
    }

    public void UpdateDetails(
        string brand,
        string model,
        string registrationNumber,
        string? vin)
    {
        if (string.IsNullOrWhiteSpace(brand) || brand.Trim().Length > 100)
            throw new DomainException("Invalid vehicle brand.");

        if (string.IsNullOrWhiteSpace(model) || model.Trim().Length > 100)
            throw new DomainException("Invalid vehicle model.");

        if (string.IsNullOrWhiteSpace(registrationNumber) ||
            registrationNumber.Trim().Length > 30)
            throw new DomainException("Invalid registration number.");

        if (vin?.Trim().Length > 17)
            throw new DomainException("Invalid VIN.");

        Brand = brand.Trim();
        Model = model.Trim();
        RegistrationNumber = registrationNumber.Trim().ToUpperInvariant();

        Vin = string.IsNullOrWhiteSpace(vin)
            ? null
            : vin.Trim().ToUpperInvariant();

        MarkAsUpdated();
    }

    public void UpdateSpecifications(
        int? manufactureYear,
        int? mileageKm,
        string? registrationCountryCode)
    {
        if (manufactureYear < 1886 ||
            manufactureYear > DateTime.UtcNow.Year + 1)
        {
            throw new DomainException("Invalid manufacture year.");
        }

        if (mileageKm < 0)
            throw new DomainException("Mileage cannot be negative.");

        var countryCode = string.IsNullOrWhiteSpace(registrationCountryCode)
            ? null
            : registrationCountryCode.Trim().ToUpperInvariant();

        if (countryCode is not null &&
            (countryCode.Length != 2 || !countryCode.All(char.IsAsciiLetter)))
        {
            throw new DomainException("Invalid registration country code.");
        }

        ManufactureYear = manufactureYear;
        MileageKm = mileageKm;
        RegistrationCountryCode = countryCode;

        MarkAsUpdated();
    }
}