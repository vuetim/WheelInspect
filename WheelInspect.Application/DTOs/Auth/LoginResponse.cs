namespace WheelInspect.Application.DTOs.Auth;

public sealed record LoginResponse(
    string AccessToken,
    DateTimeOffset ExpiresAt,
    Guid UserId,
    string FirstName,
    string LastName,
    IReadOnlyList<string> Roles,
    bool MustChangePassword
);