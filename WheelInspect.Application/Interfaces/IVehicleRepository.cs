using WheelInspect.Domain.Entities;

namespace WheelInspect.Application.Interfaces;

public interface IVehicleRepository
{
    Task<Vehicle?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<Vehicle>> GetByCustomerIdAsync(
        Guid customerId,
        CancellationToken cancellationToken);

    void Add(Vehicle vehicle);
}