using WheelInspect.Application.DTOs.Wheels;
using WheelInspect.Application.Exceptions;
using WheelInspect.Application.Interfaces;

namespace WheelInspect.Application.Features.Wheels.Commands;

public sealed class UpdateWheelCommandHandler
{
    private readonly IWheelRepository _wheelRepository;
    private readonly IVehicleRepository _vehicleRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateWheelCommandHandler(
        IWheelRepository wheelRepository,
        IVehicleRepository vehicleRepository,
        IUnitOfWork unitOfWork)
    {
        _wheelRepository = wheelRepository;
        _vehicleRepository = vehicleRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<WheelDto> HandleAsync(
        Guid id,
        SaveWheelRequest request,
        CancellationToken cancellationToken)
    {
        var wheel = await _wheelRepository.GetForUpdateAsync(
            id,
            cancellationToken)
            ?? throw new NotFoundException("Wheel not found.");

        if (request.VehicleId.HasValue)
        {
            _ = await _vehicleRepository.GetByIdAsync(
                request.VehicleId.Value,
                cancellationToken)
                ?? throw new NotFoundException("Vehicle not found.");
        }

        wheel.UpdateDetails(request.ToDomainDetails());

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return wheel.ToDto();
    }
}