namespace WheelInspect.Application.DTOs.Auth;

public sealed record AuthenticationSession(
    LoginResponse Login,
    string RefreshToken,
    DateTimeOffset RefreshTokenExpiresAt);