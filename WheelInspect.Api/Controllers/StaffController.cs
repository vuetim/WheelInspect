using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WheelInspect.Application.Constants;
using WheelInspect.Application.DTOs.Staff;
using WheelInspect.Application.Features.Staff.Commands;
using WheelInspect.Application.Features.Staff.Queries;

namespace WheelInspect.Api.Controllers;

[ApiController]
[Route("api/staff")]
[Authorize(Policy = Permissions.ManageStaff)]
public sealed class StaffController(
    CreateStaffCommandHandler createHandler,
    DeactivateStaffCommandHandler deactivateHandler,
    GetStaffByIdQueryHandler getByIdHandler,
    GetStaffQueryHandler getHandler,
    UpdateStaffCommandHandler updateHandler,
ActivateStaffCommandHandler activateHandler,
ResetStaffPasswordCommandHandler resetPasswordHandler) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(StaffDto), 201)]
    public async Task<ActionResult<StaffDto>> Create(
        CreateStaffRequest request,
        CancellationToken cancellationToken)
    {
        var staff = await createHandler.HandleAsync(
            request, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = staff.Id },
            staff);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<StaffDto>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        return Ok(await getByIdHandler.HandleAsync(
            id, cancellationToken));
    }

    [HttpGet]
    public async Task<ActionResult<StaffPageDto>> GetAll(
        CancellationToken cancellationToken,
        int page = 1,
        int pageSize = 20)
    {
        return Ok(await getHandler.HandleAsync(
            page, pageSize, cancellationToken));
    }

    [HttpPatch("{id:guid}/deactivate")]
    [ProducesResponseType(204)]
    public async Task<IActionResult> Deactivate(
        Guid id,
        CancellationToken cancellationToken)
    {
        await deactivateHandler.HandleAsync(
            id, cancellationToken);

        return NoContent();
    }
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<StaffDto>> Update(
    Guid id,
    UpdateStaffRequest request,
    CancellationToken cancellationToken)
    {
        return Ok(await updateHandler.HandleAsync(
            id, request, cancellationToken));
    }
    [HttpPatch("{id:guid}/activate")]
    [ProducesResponseType(204)]
    public async Task<IActionResult> Activate(
    Guid id,
    CancellationToken cancellationToken)
    {
        await activateHandler.HandleAsync(
            id, cancellationToken);

        return NoContent();
    }
    [HttpPost("{id:guid}/reset-password")]
    [ProducesResponseType(204)]
    public async Task<IActionResult> ResetPassword(
    Guid id,
    ResetStaffPasswordRequest request,
    CancellationToken cancellationToken)
    {
        await resetPasswordHandler.HandleAsync(
            id, request, cancellationToken);

        return NoContent();
    }
}