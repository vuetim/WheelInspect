using WheelInspect.Application.DTOs.AuditLogs;

namespace WheelInspect.Application.Interfaces;

public interface IAuditLogReader
{
    Task<AuditLogPageDto> ReadAsync(
        AuditLogQuery request,
        CancellationToken cancellationToken);
}