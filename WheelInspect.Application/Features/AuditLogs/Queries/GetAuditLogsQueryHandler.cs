using WheelInspect.Application.DTOs.AuditLogs;
using WheelInspect.Application.Interfaces;

namespace WheelInspect.Application.Features.AuditLogs.Queries;

public sealed class GetAuditLogsQueryHandler(IAuditLogReader reader)
{
    public Task<AuditLogPageDto> HandleAsync(
        AuditLogQuery request,
        CancellationToken cancellationToken)
    {
        return reader.ReadAsync(request, cancellationToken);
    }
}