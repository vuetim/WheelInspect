using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WheelInspect.Application.Constants;
using WheelInspect.Application.DTOs.AuditLogs;
using WheelInspect.Application.Features.AuditLogs.Queries;

namespace WheelInspect.Api.Controllers;

[ApiController]
[Route("api/audit-logs")]
[Authorize(Policy = Permissions.ViewAuditLogs)]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class AuditLogsController(GetAuditLogsQueryHandler handler)
    : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<AuditLogPageDto>> Get(
        [FromQuery] AuditLogQuery request,
        CancellationToken cancellationToken)
    {
        return Ok(await handler.HandleAsync(request, cancellationToken));
    }
}