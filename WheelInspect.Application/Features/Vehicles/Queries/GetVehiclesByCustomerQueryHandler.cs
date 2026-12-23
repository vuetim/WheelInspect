using WheelInspect.Application.DTOs.Vehicles;
using WheelInspect.Application.Interfaces;
using WheelInspect.Application.Exceptions;

namespace WheelInspect.Application.Features.Vehicles.Queries;

public sealed class GetVehiclesByCustomerQueryHandler
{
    private readonly IVehicleRepository _vehicleRepository;
    private readonly ICustomerRepository _customerRepository;

    public GetVehiclesByCustomerQueryHandler(
        IVehicleRepository vehicleRepository,
        ICustomerRepository customerRepository)
    {
        _vehicleRepository = vehicleRepository;
        _customerRepository = customerRepository;
    }

    public async Task<IReadOnlyList<VehicleDto>> HandleAsync(
        Guid customerId,
        CancellationToken cancellationToken)
    {
        _ = await _customerRepository.GetByIdAsync(
            customerId,
            cancellationToken)
            ?? throw new NotFoundException("Customer not found.");

        var vehicles = await _vehicleRepository
            .GetByCustomerIdAsync(customerId, cancellationToken);

        return vehicles.Select(x => x.ToDto()).ToList();
    }
}