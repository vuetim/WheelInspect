using WheelInspect.Application.DTOs.Customers;
using WheelInspect.Application.Exceptions;
using WheelInspect.Application.Interfaces;

namespace WheelInspect.Application.Features.Customers.Queries;

public sealed class GetCustomerByIdQueryHandler
{
    private readonly ICustomerRepository _repository;

    public GetCustomerByIdQueryHandler(
        ICustomerRepository repository)
    {
        _repository = repository;
    }

    public async Task<CustomerDto> HandleAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var customer = await _repository.GetByIdAsync(
            id,
            cancellationToken)
            ?? throw new NotFoundException("Customer not found.");

        return customer.ToDto();
    }
}