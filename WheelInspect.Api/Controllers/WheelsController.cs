using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WheelInspect.Application.Constants;
using WheelInspect.Application.DTOs.Wheels;
using WheelInspect.Application.Features.Wheels.Commands;
using WheelInspect.Application.Features.Wheels.Queries;

namespace WheelInspect.Api.Controllers;

[ApiController]
[Route("api/wheels")]
[Authorize(Policy = Permissions.ViewRecords)]
public sealed class WheelsController : ControllerBase
{
    private readonly CreateWheelCommandHandler _createHandler;
    private readonly UpdateWheelCommandHandler _updateHandler;
    private readonly GetWheelByIdQueryHandler _getHandler;
    private readonly GetWheelsByVehicleQueryHandler _vehicleHandler;

    public WheelsController(
        CreateWheelCommandHandler createHandler,
        UpdateWheelCommandHandler updateHandler,
        GetWheelByIdQueryHandler getHandler,
        GetWheelsByVehicleQueryHandler vehicleHandler)
    {
        _createHandler = createHandler;
        _updateHandler = updateHandler;
        _getHandler = getHandler;
        _vehicleHandler = vehicleHandler;
    }

    [HttpPost]
    [ProducesResponseType(typeof(WheelDto), 201)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [Authorize(Policy = Permissions.ManageRecords)]
    public async Task<ActionResult<WheelDto>> Create(
        SaveWheelRequest request,
        CancellationToken cancellationToken)
    {
        var wheel = await _createHandler.HandleAsync(
            request, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = wheel.Id },
            wheel);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(WheelDto), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)] 
    [Authorize(Policy = Permissions.ManageRecords)]
    public async Task<ActionResult<WheelDto>> Update(
        Guid id,
        SaveWheelRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _updateHandler.HandleAsync(
            id, request, cancellationToken));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(WheelDto), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<ActionResult<WheelDto>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        return Ok(await _getHandler.HandleAsync(
            id, cancellationToken));
    }

    [HttpGet("vehicle/{vehicleId:guid}")]
    [ProducesResponseType(typeof(IReadOnlyList<WheelDto>), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<ActionResult<IReadOnlyList<WheelDto>>> GetByVehicle(
        Guid vehicleId,
        CancellationToken cancellationToken)
    {
        return Ok(await _vehicleHandler.HandleAsync(
            vehicleId, cancellationToken));
    }
}