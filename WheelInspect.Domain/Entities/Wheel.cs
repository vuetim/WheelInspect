using WheelInspect.Domain.Enums;
using WheelInspect.Domain.Exceptions;
using WheelInspect.Domain.ValuedObjects;

namespace WheelInspect.Domain.Entities;

public sealed class Wheel : Entity
{
    public Guid? VehicleId { get; private set; }
    public string Reference { get; private set; } = null!;
    public string? SerialNumber { get; private set; }

    public WheelPosition? Position { get; private set; }

    public string? TireBrand { get; private set; }
    public string? TireModel { get; private set; }

    public int? WidthMm { get; private set; }
    public int? AspectRatio { get; private set; }
    public decimal? RimDiameterInches { get; private set; }

    public string? LoadIndex { get; private set; }
    public string? SpeedRating { get; private set; }
    public string? DotCode { get; private set; }

    public TireSeason Season { get; private set; }
    public string? StorageLocation { get; private set; }

    private Wheel()
    {
    }

    public Wheel(string reference, Guid? vehicleId = null)
        : this(new WheelDetails(reference, vehicleId))
    {
    }

    public Wheel(WheelDetails details)
    {
        UpdateDetails(details);
        UpdatedAt = null;
    }

    public void UpdateDetails(WheelDetails details)
    {
        var reference = Normalize(details.Reference, 100);

        if (reference is null)
            throw new DomainException("Wheel reference is required.");

        if (details.VehicleId == Guid.Empty)
            throw new DomainException("Invalid vehicle identifier.");

        if (details.Position.HasValue && !details.VehicleId.HasValue)
            throw new DomainException("A wheel position requires a vehicle.");

        if (details.Position.HasValue &&
            !Enum.IsDefined(details.Position.Value))
            throw new DomainException("Invalid wheel position.");

        if (!Enum.IsDefined(details.Season))
            throw new DomainException("Invalid tire season.");

        if (details.WidthMm is <= 0 or > 1000)
            throw new DomainException("Invalid tire width.");

        if (details.AspectRatio is <= 0 or > 100)
            throw new DomainException("Invalid aspect ratio.");

        if (details.RimDiameterInches is <= 0 or > 99.9m)
            throw new DomainException("Invalid rim diameter.");

        if (details.RimDiameterInches.HasValue &&
            decimal.Round(details.RimDiameterInches.Value, 1)
                != details.RimDiameterInches.Value)
        {
            throw new DomainException(
                "Rim diameter supports one decimal place.");
        }

        var serialNumber = Normalize(details.SerialNumber, 100);
        var brand = Normalize(details.TireBrand, 100);
        var model = Normalize(details.TireModel, 100);
        var loadIndex = Normalize(details.LoadIndex, 15);
        var speedRating = Normalize(details.SpeedRating, 5);
        var dotCode = Normalize(details.DotCode, 40);
        var storageLocation = Normalize(details.StorageLocation, 100);

        Reference = reference;
        VehicleId = details.VehicleId;
        SerialNumber = serialNumber;
        Position = details.Position;

        TireBrand = brand;
        TireModel = model;
        WidthMm = details.WidthMm;
        AspectRatio = details.AspectRatio;
        RimDiameterInches = details.RimDiameterInches;

        LoadIndex = loadIndex;
        SpeedRating = speedRating?.ToUpperInvariant();
        DotCode = dotCode?.ToUpperInvariant();

        Season = details.Season;
        StorageLocation = storageLocation;

        MarkAsUpdated();
    }

    public void AssignToVehicle(Guid vehicleId)
    {
        if (vehicleId == Guid.Empty)
            throw new DomainException("Invalid vehicle identifier.");

        if (VehicleId != vehicleId)
            Position = null;

        VehicleId = vehicleId;

        MarkAsUpdated();
    }

    public void RemoveFromVehicle()
    {
        VehicleId = null;
        Position = null;

        MarkAsUpdated();
    }

    private static string? Normalize(string? value, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        value = value.Trim();

        if (value.Length > maxLength)
            throw new DomainException("Field exceeds maximum length.");

        return value;
    }
}