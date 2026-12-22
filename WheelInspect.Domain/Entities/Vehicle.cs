using WheelInspect.Domain.Exceptions;

namespace WheelInspect.Domain.Entities;

public sealed class Vehicle : Entity
{
    public Guid CustomerId { get; private set; }

    public string Brand { get; private set; } = null!;
    public string Model { get; private set; } = null!;
    public string RegistrationNumber { get; private set; } = null!;
    public string? Vin { get; private set; }

    private Vehicle()
    {
    }

    public Vehicle(
        Guid customerId,
        string brand,
        string model,
        string registrationNumber,
        string? vin)
    {
        if (customerId == Guid.Empty)
            throw new DomainException("Customer is required.");

        CustomerId = customerId;

        UpdateDetails(brand, model, registrationNumber, vin);
        UpdatedAt = null;
    }

    public void UpdateDetails(
        string brand,
        string model,
        string registrationNumber,
        string? vin)
    {
        if (string.IsNullOrWhiteSpace(brand))
            throw new DomainException("Vehicle brand is required.");

        if (string.IsNullOrWhiteSpace(model))
            throw new DomainException("Vehicle model is required.");

        if (string.IsNullOrWhiteSpace(registrationNumber))
            throw new DomainException("Registration number is required.");

        Brand = brand.Trim();
        Model = model.Trim();
        RegistrationNumber = registrationNumber.Trim().ToUpperInvariant();

        Vin = string.IsNullOrWhiteSpace(vin)
            ? null
            : vin.Trim().ToUpperInvariant();

        MarkAsUpdated();
    }
}