using Microsoft.EntityFrameworkCore;
using WheelInspect.Application.Interfaces;
using WheelInspect.Domain.Entities;
using WheelInspect.Infrastructure.Persistence;

namespace WheelInspect.Infrastructure.Repositories;

public sealed class VehicleRepository : IVehicleRepository
{
    private readonly WheelInspectDbContext _context;

    public VehicleRepository(WheelInspectDbContext context)
    {
        _context = context;
    }

    public async Task<Vehicle?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        return await _context.Vehicles
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);
    }

    public async Task<IReadOnlyList<Vehicle>> GetByCustomerIdAsync(
        Guid customerId,
        CancellationToken cancellationToken)
    {
        return await _context.Vehicles
            .AsNoTracking()
            .Where(x => x.CustomerId == customerId)
            .OrderBy(x => x.RegistrationNumber)
            .ToListAsync(cancellationToken);
    }

    public void Add(Vehicle vehicle)
    {
        _context.Vehicles.Add(vehicle);
    }
}