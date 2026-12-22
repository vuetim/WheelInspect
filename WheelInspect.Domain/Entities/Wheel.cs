using WheelInspect.Domain.Exceptions;

namespace WheelInspect.Domain.Entities;

public sealed class Wheel : Entity
{
    public Guid? VehicleId { get; private set; }
    public string Reference { get; private set; } = null!;

    private Wheel()
    {
    }

    public Wheel(string reference, Guid? vehicleId = null)
    {
        if (string.IsNullOrWhiteSpace(reference))
            throw new DomainException("Wheel reference is required.");

        if (vehicleId == Guid.Empty)
            throw new DomainException("Invalid vehicle identifier.");

        Reference = reference.Trim();
        VehicleId = vehicleId;
    }

    public void AssignToVehicle(Guid vehicleId)
    {
        if (vehicleId == Guid.Empty)
            throw new DomainException("Invalid vehicle identifier.");

        VehicleId = vehicleId;
        MarkAsUpdated();
    }

    public void RemoveFromVehicle()
    {
        VehicleId = null;
        MarkAsUpdated();
    }
}