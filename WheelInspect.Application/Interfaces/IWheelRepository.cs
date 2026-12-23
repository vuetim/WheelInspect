using WheelInspect.Domain.Entities;

namespace WheelInspect.Application.Interfaces;

public interface IWheelRepository
{
    Task<Wheel?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken);

    Task<Wheel?> GetForUpdateAsync(
        Guid id,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<Wheel>> GetByVehicleIdAsync(
        Guid vehicleId,
        CancellationToken cancellationToken);

    void Add(Wheel wheel);
}