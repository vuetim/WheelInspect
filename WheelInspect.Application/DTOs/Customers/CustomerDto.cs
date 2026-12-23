using WheelInspect.Domain.Enums;

namespace WheelInspect.Application.DTOs.Customers;

public sealed record CustomerDto(
    Guid Id,
    string FirstName,
    string LastName,
    string? Email,
    string? PhoneNumber,
    CustomerType Type,
    string? CompanyName,
    string? TaxNumber,
    string? AddressLine,
    string? City,
    string? PostalCode,
    string? CountryCode
);