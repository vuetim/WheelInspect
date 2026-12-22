using Microsoft.EntityFrameworkCore;
using WheelInspect.Application.Interfaces;
using WheelInspect.Domain.Entities;
using WheelInspect.Infrastructure.Persistence;

namespace WheelInspect.Infrastructure.Repositories;

public sealed class CustomerRepository : ICustomerRepository
{
    private readonly WheelInspectDbContext _context;

    public CustomerRepository(WheelInspectDbContext context)
    {
        _context = context;
    }

    public async Task<Customer?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        return await _context.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);
    }

    public void Add(Customer customer)
    {
        _context.Customers.Add(customer);
    }
}