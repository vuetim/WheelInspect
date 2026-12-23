using System.ComponentModel.DataAnnotations;

namespace WheelInspect.Application.DTOs.Staff;

public sealed record CreateStaffRequest(
    [Required, MaxLength(100)] string FirstName,
    [Required, MaxLength(100)] string LastName,
    [Required, EmailAddress, MaxLength(254)] string Email,
    [Required, MinLength(12), MaxLength(256)] string Password,
    [Required] string Role
);