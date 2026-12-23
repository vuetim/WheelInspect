using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WheelInspect.Application.Constants;
using WheelInspect.Application.DTOs.Vehicles;
using WheelInspect.Application.Features.Vehicles.Commands;
using WheelInspect.Application.Features.Vehicles.Queries;

namespace WheelInspect.Api.Controllers;

[ApiController]
[Route("api/vehicles")]
[Authorize(Policy = Permissions.ViewRecords)]

public sealed class VehiclesController : ControllerBase
{
    private readonly CreateVehicleCommandHandler _createHandler;
    private readonly GetVehicleByIdQueryHandler _getHandler;
    private readonly GetVehiclesByCustomerQueryHandler _customerHandler;

    public VehiclesController(
        CreateVehicleCommandHandler createHandler,
        GetVehicleByIdQueryHandler getHandler,
        GetVehiclesByCustomerQueryHandler customerHandler)
    {
        _createHandler = createHandler;
        _getHandler = getHandler;
        _customerHandler = customerHandler;
    }

    [HttpPost]
    [ProducesResponseType(typeof(VehicleDto), 201)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [Authorize(Policy = Permissions.ManageRecords)]
    public async Task<ActionResult<VehicleDto>> Create(
        CreateVehicleRequest request,
        CancellationToken cancellationToken)
    {
        var vehicle = await _createHandler.HandleAsync(
            request, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = vehicle.Id },
            vehicle);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(VehicleDto), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<ActionResult<VehicleDto>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        return Ok(await _getHandler.HandleAsync(
            id, cancellationToken));
    }

    [HttpGet("customer/{customerId:guid}")]
    [ProducesResponseType(typeof(IReadOnlyList<VehicleDto>), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<ActionResult<IReadOnlyList<VehicleDto>>> GetByCustomer(
        Guid customerId,
        CancellationToken cancellationToken)
    {
        return Ok(await _customerHandler.HandleAsync(
            customerId, cancellationToken));
    }
}