using WheelInspect.Application.DTOs.Auth;
using WheelInspect.Application.Interfaces;

namespace WheelInspect.Application.Features.Auth.Commands;

public sealed class LoginCommandHandler
{
    private readonly IStaffAuthenticationService _authentication;

    public LoginCommandHandler(
        IStaffAuthenticationService authentication)
    {
        _authentication = authentication;
    }

    public Task<AuthenticationSession?> HandleAsync(
      LoginRequest request,
      CancellationToken cancellationToken)
    {
        return _authentication.LoginAsync(
            request, cancellationToken);
    }
}