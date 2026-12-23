using WheelInspect.Application.DTOs.Customers;
using WheelInspect.Domain.Entities;

namespace WheelInspect.Application.Features.Customers;

internal static class CustomerMapping
{
    public static CustomerDto ToDto(this Customer customer)
    {
        return new CustomerDto(
        customer.Id,
        customer.FirstName,
        customer.LastName,
        customer.Email,
        customer.PhoneNumber,
        customer.Type,
        customer.CompanyName,
        customer.TaxNumber,
        customer.AddressLine,
        customer.City,
        customer.PostalCode,
        customer.CountryCode);
    }
    }