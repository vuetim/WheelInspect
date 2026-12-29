using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WheelInspect.Application.Constants;
using WheelInspect.Application.DTOs.Inspections;
using WheelInspect.Application.Features.Inspections.Commands;
using WheelInspect.Application.Features.Inspections.Queries;

namespace WheelInspect.Api.Controllers;

[ApiController]
[Route("api/inspections")]
[Authorize(Policy = Permissions.PerformInspections)]
public sealed class InspectionsController(
    CreateInspectionCommandHandler createHandler,
    GetInspectionByIdQueryHandler getByIdHandler,
    ConfirmInspectionCommandHandler confirmHandler) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(InspectionDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<InspectionDto>> Create(
        CreateInspectionRequest request,
        ConfirmInspectionCommandHandler confirmHandler,
        CancellationToken cancellationToken)
    {
        var inspection = await createHandler.HandleAsync(
            request, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = inspection.Id },
            inspection);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(InspectionDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<InspectionDto>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        return Ok(await getByIdHandler.HandleAsync(id, cancellationToken));
    }
    [HttpPost("{id:guid}/confirm")]
    [ProducesResponseType(typeof(InspectionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<InspectionDto>> Confirm(
    Guid id,
    ConfirmInspectionRequest request,
    CancellationToken cancellationToken)
    {
        return Ok(await confirmHandler.HandleAsync(id, request, cancellationToken));
    }
}