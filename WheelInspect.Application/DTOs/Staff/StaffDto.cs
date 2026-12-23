namespace WheelInspect.Application.DTOs.Staff;

public sealed record StaffDto(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    bool IsActive,
    DateTimeOffset CreatedAt,
    IReadOnlyList<string> Roles,
    bool MustChangePassword
);