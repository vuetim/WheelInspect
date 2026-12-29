using Microsoft.EntityFrameworkCore;
using WheelInspect.Application.DTOs.AuditLogs;
using WheelInspect.Application.Interfaces;
using WheelInspect.Infrastructure.Persistence;

namespace WheelInspect.Infrastructure.Repositories;

public sealed class AuditLogReader(WheelInspectDbContext context)
    : IAuditLogReader
{
    public async Task<AuditLogPageDto> ReadAsync(
        AuditLogQuery request,
        CancellationToken cancellationToken)
    {
        var query = context.AuditLogs.AsNoTracking();

        var entityType = request.EntityType?.Trim();

        if (!string.IsNullOrEmpty(entityType))
            query = query.Where(log => log.EntityType == entityType);

        if (request.EntityId is Guid entityId)
            query = query.Where(log => log.EntityId == entityId);

        if (request.ActorUserId is Guid actorUserId)
            query = query.Where(log => log.ActorUserId == actorUserId);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(log => log.OccurredAtUtc)
            .ThenByDescending(log => log.Id)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(log => new AuditLogDto(
                log.Id,
                log.ActorUserId,
                log.EntityType,
                log.EntityId,
                log.Action,
                log.Details,
                log.OccurredAtUtc))
            .ToListAsync(cancellationToken);

        return new AuditLogPageDto(
            items, request.Page, request.PageSize, totalCount);
    }
}