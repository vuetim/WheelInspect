namespace WheelInspect.Application.DTOs.Auth;

public sealed record AccountProfileDto(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    bool MustChangePassword,
    IReadOnlyList<string> Roles
);