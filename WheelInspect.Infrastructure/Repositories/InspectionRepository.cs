using Microsoft.EntityFrameworkCore;
using WheelInspect.Application.Interfaces;
using WheelInspect.Domain.Entities;
using WheelInspect.Infrastructure.Persistence;

namespace WheelInspect.Infrastructure.Repositories;

public sealed class InspectionRepository(WheelInspectDbContext context)
    : IInspectionRepository
{
    public Task<Inspection?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        return context.Inspections
            .AsNoTracking()
            .SingleOrDefaultAsync(
                inspection => inspection.Id == id,
                cancellationToken);
    }
    public Task<Inspection?> GetForUpdateAsync(
    Guid id,
    CancellationToken cancellationToken)
    {
        return context.Inspections.SingleOrDefaultAsync(
            inspection => inspection.Id == id,
            cancellationToken);
    }
    public void Add(Inspection inspection)
    {
        context.Inspections.Add(inspection);
    }
}