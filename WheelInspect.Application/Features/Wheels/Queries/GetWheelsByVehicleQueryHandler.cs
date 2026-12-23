using WheelInspect.Application.DTOs.Wheels;
using WheelInspect.Application.Exceptions;
using WheelInspect.Application.Interfaces;

namespace WheelInspect.Application.Features.Wheels.Queries;

public sealed class GetWheelsByVehicleQueryHandler
{
    private readonly IWheelRepository _wheelRepository;
    private readonly IVehicleRepository _vehicleRepository;

    public GetWheelsByVehicleQueryHandler(
        IWheelRepository wheelRepository,
        IVehicleRepository vehicleRepository)
    {
        _wheelRepository = wheelRepository;
        _vehicleRepository = vehicleRepository;
    }

    public async Task<IReadOnlyList<WheelDto>> HandleAsync(
        Guid vehicleId,
        CancellationToken cancellationToken)
    {
        _ = await _vehicleRepository.GetByIdAsync(
            vehicleId,
            cancellationToken)
            ?? throw new NotFoundException("Vehicle not found.");

        var wheels = await _wheelRepository.GetByVehicleIdAsync(
            vehicleId,
            cancellationToken);

        return wheels.Select(x => x.ToDto()).ToList();
    }
}