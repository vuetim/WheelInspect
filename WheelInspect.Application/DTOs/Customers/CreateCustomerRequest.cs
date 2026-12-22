using System.ComponentModel.DataAnnotations;

namespace WheelInspect.Application.DTOs.Customers;

public sealed record CreateCustomerRequest(
    [Required, MaxLength(100)] string FirstName,
    [Required, MaxLength(100)] string LastName,
    [EmailAddress, MaxLength(254)] string? Email,
    [MaxLength(30)] string? PhoneNumber
);