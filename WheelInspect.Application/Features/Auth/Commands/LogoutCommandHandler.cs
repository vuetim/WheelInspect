using WheelInspect.Application.Interfaces;

namespace WheelInspect.Application.Features.Auth.Commands;

public sealed class LogoutCommandHandler(
    IStaffAuthenticationService authentication)
{
    public Task HandleAsync(
        string refreshToken,
        CancellationToken cancellationToken)
    {
        return authentication.LogoutAsync(
            refreshToken, cancellationToken);
    }
}