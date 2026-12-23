using System.ComponentModel.DataAnnotations;

namespace WheelInspect.Application.DTOs.Auth;

public sealed record LoginRequest(
    [Required, EmailAddress, MaxLength(254)] string Email,
    [Required, MaxLength(256)] string Password
);