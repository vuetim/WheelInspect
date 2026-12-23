using WheelInspect.Application.DTOs.Auth;
using WheelInspect.Application.Interfaces;

namespace WheelInspect.Application.Features.Auth.Commands;

public sealed class RefreshTokenCommandHandler(
    IStaffAuthenticationService authentication)
{
    public Task<AuthenticationSession?> HandleAsync(
        string refreshToken,
        CancellationToken cancellationToken)
    {
        return authentication.RefreshAsync(
            refreshToken, cancellationToken);
    }
}