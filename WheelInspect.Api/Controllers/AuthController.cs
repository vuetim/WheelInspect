using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using WheelInspect.Application.Constants;
using WheelInspect.Application.DTOs.Auth;
using WheelInspect.Application.Features.Auth.Commands;
using WheelInspect.Application.Features.Auth.Queries;

namespace WheelInspect.Api.Controllers;

[ApiController]
[Route("api/auth")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class AuthController(
    LoginCommandHandler loginHandler,
    RefreshTokenCommandHandler refreshHandler,
    LogoutCommandHandler logoutHandler,
    ChangePasswordCommandHandler changePasswordHandler,
    GetCurrentUserQueryHandler currentUserHandler) : ControllerBase
{
    private const string RefreshCookie =
        "__Host-wheelinspect-refresh";

    [AllowAnonymous]
    [EnableRateLimiting("login")]
    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponse), 200)]
    [ProducesResponseType(401)]
    public async Task<ActionResult<LoginResponse>> Login(
        LoginRequest request,
        [FromHeader(Name = "X-WheelInspect-Request")] string? requestHeader,
        CancellationToken cancellationToken)
    {
        if (requestHeader != "1")
            return BadRequest();

        var session = await loginHandler.HandleAsync(
            request, cancellationToken);

        if (session is null)
        {
            return Problem(
                statusCode: 401,
                detail: "Invalid credentials or account unavailable.");
        }

        SetRefreshCookie(session);

        return Ok(session.Login);
    }

    [AllowAnonymous]
    [EnableRateLimiting("refresh")]
    [HttpPost("refresh")]
    [ProducesResponseType(typeof(LoginResponse), 200)]
    [ProducesResponseType(401)]
    public async Task<ActionResult<LoginResponse>> Refresh(
        [FromHeader(Name = "X-WheelInspect-Request")] string? requestHeader,
        CancellationToken cancellationToken)
    {
        if (requestHeader != "1")
            return BadRequest();

        if (!Request.Cookies.TryGetValue(
                RefreshCookie, out var token))
            return Unauthorized();

        var session = await refreshHandler.HandleAsync(
            token, cancellationToken);

        if (session is null)
        {
            DeleteRefreshCookie();
            return Unauthorized();
        }

        SetRefreshCookie(session);

        return Ok(session.Login);
    }

    [AllowAnonymous]
    [EnableRateLimiting("refresh")]
    [HttpPost("logout")]
    [ProducesResponseType(204)]
    public async Task<IActionResult> Logout(
        [FromHeader(Name = "X-WheelInspect-Request")] string? requestHeader,
        CancellationToken cancellationToken)
    {
        if (requestHeader != "1")
            return BadRequest();

        if (Request.Cookies.TryGetValue(
                RefreshCookie, out var token))
        {
            await logoutHandler.HandleAsync(
                token, cancellationToken);
        }

        DeleteRefreshCookie();

        return NoContent();
    }

    private void SetRefreshCookie(AuthenticationSession session)
    {
        Response.Cookies.Append(
            RefreshCookie,
            session.RefreshToken,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                IsEssential = true,
                Path = "/",
                Expires = session.RefreshTokenExpiresAt
            });
    }

    private void DeleteRefreshCookie()
    {
        Response.Cookies.Delete(
            RefreshCookie,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Path = "/"
            });
    }
    [Authorize(Policy = Permissions.AccountAccess)]
    [HttpGet("me")]
    public async Task<ActionResult<AccountProfileDto>> GetMe(
    CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(User.FindFirst("sub")?.Value, out var userId))
            return Unauthorized();

        return Ok(await currentUserHandler.HandleAsync(
            userId, cancellationToken));
    }
    [Authorize(Policy = Permissions.AccountAccess)]
    [EnableRateLimiting("login")]
    [HttpPost("change-password")]
    [ProducesResponseType(204)]
    public async Task<IActionResult> ChangePassword(
    ChangePasswordRequest request,
    CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(User.FindFirst("sub")?.Value, out var userId))
            return Unauthorized();

        await changePasswordHandler.HandleAsync(
            userId, request, cancellationToken);

        DeleteRefreshCookie();

        return NoContent();
    }
}