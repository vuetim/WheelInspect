using System.ComponentModel.DataAnnotations;

namespace WheelInspect.Application.DTOs.Staff;

public sealed record UpdateStaffRequest(
    [Required, MaxLength(100)] string FirstName,
    [Required, MaxLength(100)] string LastName,
    [Required, EmailAddress, MaxLength(254)] string Email,
    [Required] string Role
);