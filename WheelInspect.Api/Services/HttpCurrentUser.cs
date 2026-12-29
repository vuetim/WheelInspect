using WheelInspect.Application.Interfaces;

namespace WheelInspect.Api.Services;

public sealed class HttpCurrentUser(
    IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    public Guid UserId
    {
        get
        {
            var principal = httpContextAccessor.HttpContext?.User;

            if (principal?.Identity?.IsAuthenticated == true &&
                Guid.TryParse(principal.FindFirst("sub")?.Value, out var id))
            {
                return id;
            }

            throw new InvalidOperationException(
                "An authenticated user is required to record an audit event.");
        }
    }
}