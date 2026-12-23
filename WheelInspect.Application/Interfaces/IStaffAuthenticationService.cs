using WheelInspect.Application.DTOs.Auth;

namespace WheelInspect.Application.Interfaces;

public interface IStaffAuthenticationService
{
    Task<AuthenticationSession?> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken);

    Task<AuthenticationSession?> RefreshAsync(
        string refreshToken,
        CancellationToken cancellationToken);

    Task LogoutAsync(
        string refreshToken,
        CancellationToken cancellationToken);
    Task<AccountProfileDto> GetMeAsync(
    Guid userId,
    CancellationToken cancellationToken);

    Task ChangePasswordAsync(
        Guid userId,
        ChangePasswordRequest request,
        CancellationToken cancellationToken);
}