using WheelInspect.Application.DTOs.Wheels;
using WheelInspect.Application.Exceptions;
using WheelInspect.Application.Interfaces;
using WheelInspect.Domain.Entities;

namespace WheelInspect.Application.Features.Wheels.Commands;

public sealed class CreateWheelCommandHandler
{
    private readonly IWheelRepository _wheelRepository;
    private readonly IVehicleRepository _vehicleRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateWheelCommandHandler(
        IWheelRepository wheelRepository,
        IVehicleRepository vehicleRepository,
        IUnitOfWork unitOfWork)
    {
        _wheelRepository = wheelRepository;
        _vehicleRepository = vehicleRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<WheelDto> HandleAsync(
        SaveWheelRequest request,
        CancellationToken cancellationToken)
    {
        var wheel = new Wheel(request.ToDomainDetails());

        if (wheel.VehicleId.HasValue)
        {
            _ = await _vehicleRepository.GetByIdAsync(
                wheel.VehicleId.Value,
                cancellationToken)
                ?? throw new NotFoundException("Vehicle not found.");
        }

        _wheelRepository.Add(wheel);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return wheel.ToDto();
    }
}