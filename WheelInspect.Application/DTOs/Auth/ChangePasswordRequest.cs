using System.ComponentModel.DataAnnotations;

namespace WheelInspect.Application.DTOs.Auth;

public sealed record ChangePasswordRequest(
    [Required, MaxLength(256)] string CurrentPassword,
    [Required, MinLength(12), MaxLength(256)] string NewPassword
);