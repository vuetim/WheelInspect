using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using WheelInspect.Application.DTOs.Auth;
using WheelInspect.Application.Exceptions;
using WheelInspect.Application.Interfaces;
using WheelInspect.Infrastructure.Persistence;

namespace WheelInspect.Infrastructure.Authentication;

public sealed class StaffAuthenticationService
    : IStaffAuthenticationService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly JwtSettings _jwtSettings;
    private readonly WheelInspectDbContext _context;

    public StaffAuthenticationService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        JwtSettings jwtSettings,
        WheelInspectDbContext context)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _jwtSettings = jwtSettings;
        _context = context;
    }

    public async Task<AuthenticationSession?> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var user = await _userManager.FindByEmailAsync(
            request.Email.Trim());

        if (user is null || !user.IsActive)
            return null;

        var result = await _signInManager.CheckPasswordSignInAsync(
            user,
            request.Password,
            lockoutOnFailure: true);

        if (!result.Succeeded || user.TwoFactorEnabled)
            return null;

        var now = DateTimeOffset.UtcNow;
        var rawToken = GenerateRefreshToken();

        var refreshToken = new RefreshToken(
     user.Id,
     Guid.NewGuid(),
     HashToken(rawToken),
     now,
     now.AddDays(7),
     user.SecurityStamp
         ?? throw new InvalidOperationException("Security stamp missing."));

        var session = await CreateSessionAsync(
            user, refreshToken, rawToken);

        _context.RefreshTokens.Add(refreshToken);

        await _context.SaveChangesAsync(cancellationToken);

        return session;
    }

    public async Task<AuthenticationSession?> RefreshAsync(
        string refreshToken,
        CancellationToken cancellationToken)
    {
        if (!IsValidTokenFormat(refreshToken))
            return null;

        var hash = HashToken(refreshToken);

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken);

        var family = await GetTokenFamilyAsync(
            hash, cancellationToken);

        var currentToken = family.SingleOrDefault(
            x => x.TokenHash == hash);

        if (currentToken is null)
            return null;

        var now = DateTimeOffset.UtcNow;

        if (currentToken.RevokedAt.HasValue)
        {
            RevokeFamily(family, now);

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return null;
        }

        if (!currentToken.IsActive(now))
            return null;

        var user = await _userManager.FindByIdAsync(
            currentToken.UserId.ToString());
        if (user is null ||
            !user.IsActive ||
            user.TwoFactorEnabled ||
            user.SecurityStamp is null ||
            currentToken.SecurityStamp != user.SecurityStamp ||
            await _userManager.IsLockedOutAsync(user))
        {
            RevokeFamily(family, now);

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return null;
        }

        var rawToken = GenerateRefreshToken();

        var replacement = new RefreshToken(
     user.Id,
     currentToken.FamilyId,
     HashToken(rawToken),
     now,
     currentToken.ExpiresAt,
     user.SecurityStamp);

        var session = await CreateSessionAsync(
            user, replacement, rawToken);

        currentToken.Revoke(now, replacement.Id);

        _context.RefreshTokens.Add(replacement);

        await _context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return session;
    }

    public async Task LogoutAsync(
        string refreshToken,
        CancellationToken cancellationToken)
    {
        if (!IsValidTokenFormat(refreshToken))
            return;

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken);

        var family = await GetTokenFamilyAsync(
            HashToken(refreshToken),
            cancellationToken);

        RevokeFamily(family, DateTimeOffset.UtcNow);

        await _context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    private async Task<List<RefreshToken>> GetTokenFamilyAsync(
        string hash,
        CancellationToken cancellationToken)
    {
        var familyId = await _context.RefreshTokens
            .AsNoTracking()
            .Where(x => x.TokenHash == hash)
            .Select(x => (Guid?)x.FamilyId)
            .SingleOrDefaultAsync(cancellationToken);

        if (!familyId.HasValue)
            return [];

        return await _context.RefreshTokens
            .FromSqlInterpolated($"""
                SELECT *
                FROM [RefreshTokens] WITH (UPDLOCK, HOLDLOCK)
                WHERE [FamilyId] = {familyId.Value}
                """)
            .ToListAsync(cancellationToken);
    }

    private async Task<AuthenticationSession> CreateSessionAsync(
        ApplicationUser user,
        RefreshToken refreshToken,
        string rawRefreshToken)
    {
        var roles = await _userManager.GetRolesAsync(user);

        var claims = new List<Claim>
        {
            new("sub", user.Id.ToString()),
            new("jti", Guid.NewGuid().ToString()),
            new("sid", refreshToken.FamilyId.ToString()),
            new("name", $"{user.FirstName} {user.LastName}"),
            new("pwd_change", user.MustChangePassword ? "true" : "false")
        };

        claims.AddRange(
            roles.Select(role => new Claim("role", role)));

        var expiresAt = DateTimeOffset.UtcNow
            .AddMinutes(_jwtSettings.AccessTokenMinutes);

        if (expiresAt > refreshToken.ExpiresAt)
            expiresAt = refreshToken.ExpiresAt;

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Issuer = _jwtSettings.Issuer,
            Audience = _jwtSettings.Audience,
            Expires = expiresAt.UtcDateTime,

            SigningCredentials = new SigningCredentials(
                _jwtSettings.SigningKey,
                SecurityAlgorithms.HmacSha256)
        };

        var accessToken =
            new JsonWebTokenHandler().CreateToken(descriptor);

        var login = new LoginResponse(
    accessToken,
    expiresAt,
    user.Id,
    user.FirstName,
    user.LastName,
    roles.ToList(),
    user.MustChangePassword);

        return new AuthenticationSession(
            login,
            rawRefreshToken,
            refreshToken.ExpiresAt);
    }

    private static void RevokeFamily(
        IEnumerable<RefreshToken> family,
        DateTimeOffset now)
    {
        foreach (var token in family)
            token.Revoke(now);
    }

    private static bool IsValidTokenFormat(string token)
    {
        return token is { Length: 64 }
            && token.All(Uri.IsHexDigit);
    }

    private static string GenerateRefreshToken()
    {
        return Convert.ToHexString(
            RandomNumberGenerator.GetBytes(32));
    }

    private static string HashToken(string token)
    {
        return Convert.ToHexString(
            SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    }

    public async Task<AccountProfileDto> GetMeAsync(
    Guid userId,
    CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var user = await _userManager.FindByIdAsync(userId.ToString())
            ?? throw new NotFoundException("User not found.");

        var roles = await _userManager.GetRolesAsync(user);

        return new AccountProfileDto(
            user.Id,
            user.FirstName,
            user.LastName,
            user.Email!,
            user.MustChangePassword,
            roles.ToList());
    }
    public async Task ChangePasswordAsync(
    Guid userId,
    ChangePasswordRequest request,
    CancellationToken cancellationToken)
    {
        if (request.CurrentPassword == request.NewPassword)
        {
            throw new StaffValidationException(
                "The new password must be different.");
        }

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken);

        var user = await _userManager.FindByIdAsync(userId.ToString())
            ?? throw new NotFoundException("User not found.");

        if (!user.IsActive)
            throw new StaffValidationException("Account unavailable.");

        user.MustChangePassword = false;

        var result = await _userManager.ChangePasswordAsync(
            user,
            request.CurrentPassword,
            request.NewPassword);

        if (!result.Succeeded)
        {
            throw new StaffValidationException(
                string.Join(" ",
                    result.Errors.Select(x => x.Description)));
        }

        var now = DateTimeOffset.UtcNow;

        await _context.RefreshTokens
            .Where(x => x.UserId == userId && x.RevokedAt == null)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(
                    x => x.RevokedAt,
                    (DateTimeOffset?)now),
                cancellationToken);

        await transaction.CommitAsync(cancellationToken);
    }
}