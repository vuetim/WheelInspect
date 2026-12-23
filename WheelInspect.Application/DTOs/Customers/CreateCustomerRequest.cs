using System.ComponentModel.DataAnnotations;
using WheelInspect.Domain.Enums;

namespace WheelInspect.Application.DTOs.Customers;

public sealed record CreateCustomerRequest(
    [Required, MaxLength(100)] string FirstName,
    [Required, MaxLength(100)] string LastName,
    [EmailAddress, MaxLength(254)] string? Email,
    [MaxLength(30)] string? PhoneNumber,
    CustomerType Type = CustomerType.Individual,
    [MaxLength(200)] string? CompanyName = null,
    [MaxLength(50)] string? TaxNumber = null,
    [MaxLength(250)] string? AddressLine = null,
    [MaxLength(100)] string? City = null,
    [MaxLength(20)] string? PostalCode = null,
    [MaxLength(2)] string? CountryCode = null
);