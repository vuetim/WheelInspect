using WheelInspect.Application.DTOs.Auth;
using WheelInspect.Application.Interfaces;

namespace WheelInspect.Application.Features.Auth.Queries;

public sealed class GetCurrentUserQueryHandler(
    IStaffAuthenticationService authentication)
{
    public Task<AccountProfileDto> HandleAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return authentication.GetMeAsync(
            userId, cancellationToken);
    }
}