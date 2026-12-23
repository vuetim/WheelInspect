using Microsoft.EntityFrameworkCore;
using WheelInspect.Application.Interfaces;
using WheelInspect.Domain.Entities;
using WheelInspect.Infrastructure.Persistence;

namespace WheelInspect.Infrastructure.Repositories;

public sealed class WheelRepository : IWheelRepository
{
    private readonly WheelInspectDbContext _context;

    public WheelRepository(WheelInspectDbContext context)
    {
        _context = context;
    }

    public async Task<Wheel?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        return await _context.Wheels
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<Wheel?> GetForUpdateAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        return await _context.Wheels
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Wheel>> GetByVehicleIdAsync(
        Guid vehicleId,
        CancellationToken cancellationToken)
    {
        return await _context.Wheels
            .AsNoTracking()
            .Where(x => x.VehicleId == vehicleId)
            .OrderBy(x => x.Reference)
            .ToListAsync(cancellationToken);
    }

    public void Add(Wheel wheel)
    {
        _context.Wheels.Add(wheel);
    }
}