using WheelInspect.Application.DTOs.Auth;
using WheelInspect.Application.Interfaces;

namespace WheelInspect.Application.Features.Auth.Commands;

public sealed class ChangePasswordCommandHandler(
    IStaffAuthenticationService authentication)
{
    public Task HandleAsync(
        Guid userId,
        ChangePasswordRequest request,
        CancellationToken cancellationToken)
    {
        return authentication.ChangePasswordAsync(
            userId, request, cancellationToken);
    }
}