using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace WheelInspect.Infrastructure.Authentication;

public sealed class JwtSettings
{
    public string Issuer { get; }
    public string Audience { get; }
    public int AccessTokenMinutes { get; }
    public SymmetricSecurityKey SigningKey { get; }

    public JwtSettings(IConfiguration configuration)
    {
        Issuer = configuration["Jwt:Issuer"]
            ?? throw new InvalidOperationException("JWT issuer missing.");

        Audience = configuration["Jwt:Audience"]
            ?? throw new InvalidOperationException("JWT audience missing.");

        var key = configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("JWT key missing.");

        var keyBytes = Convert.FromBase64String(key);

        if (keyBytes.Length < 32)
            throw new InvalidOperationException("JWT key is too short.");

        SigningKey = new SymmetricSecurityKey(keyBytes);

        AccessTokenMinutes =
            configuration.GetValue<int>("Jwt:AccessTokenMinutes");

        if (AccessTokenMinutes is < 1 or > 60)
            throw new InvalidOperationException("Invalid JWT expiration.");
    }
}