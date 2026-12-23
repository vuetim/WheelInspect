using WheelInspect.Application.DTOs.Customers;
using WheelInspect.Application.Interfaces;
using WheelInspect.Domain.Entities;

namespace WheelInspect.Application.Features.Customers.Commands;

public sealed class CreateCustomerCommandHandler
{
    private readonly ICustomerRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateCustomerCommandHandler(
        ICustomerRepository repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<CustomerDto> HandleAsync(
        CreateCustomerRequest request,
        CancellationToken cancellationToken)
    {
        var customer = new Customer(
    request.FirstName,
    request.LastName,
    request.Email,
    request.PhoneNumber,
    request.Type,
    request.CompanyName,
    request.TaxNumber,
    request.AddressLine,
    request.City,
    request.PostalCode,
    request.CountryCode);

        _repository.Add(customer);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return customer.ToDto();
    }
}