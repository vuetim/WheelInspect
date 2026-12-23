using WheelInspect.Application.DTOs.Vehicles;
using WheelInspect.Application.Exceptions;
using WheelInspect.Application.Interfaces;

namespace WheelInspect.Application.Features.Vehicles.Queries;

public sealed class GetVehicleByIdQueryHandler
{
    private readonly IVehicleRepository _repository;

    public GetVehicleByIdQueryHandler(
        IVehicleRepository repository)
    {
        _repository = repository;
    }

    public async Task<VehicleDto> HandleAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var vehicle = await _repository.GetByIdAsync(
            id,
            cancellationToken)
            ?? throw new NotFoundException("Vehicle not found.");

        return vehicle.ToDto();
    }
}