using WheelInspect.Domain.Entities;

namespace WheelInspect.Application.Interfaces;

public interface ICustomerRepository
{
    Task<Customer?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken);

    void Add(Customer customer);
}