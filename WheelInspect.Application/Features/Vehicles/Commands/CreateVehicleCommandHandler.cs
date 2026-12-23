using WheelInspect.Application.DTOs.Vehicles;
using WheelInspect.Application.Exceptions;
using WheelInspect.Application.Interfaces;
using WheelInspect.Domain.Entities;

namespace WheelInspect.Application.Features.Vehicles.Commands;

public sealed class CreateVehicleCommandHandler
{
    private readonly IVehicleRepository _vehicleRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateVehicleCommandHandler(
        IVehicleRepository vehicleRepository,
        ICustomerRepository customerRepository,
        IUnitOfWork unitOfWork)
    {
        _vehicleRepository = vehicleRepository;
        _customerRepository = customerRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<VehicleDto> HandleAsync(
        CreateVehicleRequest request,
        CancellationToken cancellationToken)
    {
        var customer = await _customerRepository.GetByIdAsync(
            request.CustomerId,
            cancellationToken)
            ?? throw new NotFoundException("Customer not found.");

        var vehicle = new Vehicle(
     customer.Id,
     request.Brand,
     request.Model,
     request.RegistrationNumber,
     request.Vin,
     request.ManufactureYear,
     request.MileageKm,
     request.RegistrationCountryCode);

        _vehicleRepository.Add(vehicle);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return vehicle.ToDto();
    }
}