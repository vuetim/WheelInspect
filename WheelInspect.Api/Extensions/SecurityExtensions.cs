using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using WheelInspect.Application.Constants;
using WheelInspect.Infrastructure.Authentication;
using WheelInspect.Infrastructure.Persistence;

namespace WheelInspect.Api.Extensions;

public static class SecurityExtensions
{
    public static IServiceCollection AddWheelInspectSecurity(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var jwtSettings = new JwtSettings(configuration);

        services.AddSingleton(jwtSettings);
        services.AddDataProtection();

        services.AddAuthentication(
            JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;

                options.TokenValidationParameters =
                    new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,

                        ValidIssuer = jwtSettings.Issuer,
                        ValidAudience = jwtSettings.Audience,
                        IssuerSigningKey = jwtSettings.SigningKey,

                        ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                        NameClaimType = "name",
                        RoleClaimType = "role",
                        ClockSkew = TimeSpan.FromSeconds(30)
                    };

                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = async context =>
                    {
                        var userManager = context.HttpContext
                            .RequestServices
                            .GetRequiredService<UserManager<ApplicationUser>>();

                        var userId = context.Principal?
                            .FindFirst("sub")?.Value;

                        var user = userId is null
                            ? null
                            : await userManager.FindByIdAsync(userId);

                        if (user is null || !user.IsActive)
                        {
                            context.Fail("Invalid user.");
                            return;
                        }

                        var sessionId = context.Principal?
                            .FindFirst("sid")?.Value;

                        if (!Guid.TryParse(sessionId, out var familyId))
                        {
                            context.Fail("Invalid session.");
                            return;
                        }

                        var dbContext = context.HttpContext
                            .RequestServices
                            .GetRequiredService<WheelInspectDbContext>();

                        var now = DateTimeOffset.UtcNow;

                        var sessionActive = await dbContext.RefreshTokens
       .AnyAsync(x =>
           x.FamilyId == familyId &&
           x.UserId == user.Id &&
           x.SecurityStamp != null &&
           x.SecurityStamp == user.SecurityStamp &&
           x.RevokedAt == null &&
           x.ExpiresAt > now,
           context.HttpContext.RequestAborted);

                        if (!sessionActive)
                        {
                            context.Fail("Session expired or revoked.");
                            return;
                        }

                        var passwordChangeRequired =
                            user.MustChangePassword ? "true" : "false";

                        if (context.Principal?.FindFirst("pwd_change")?.Value
                            != passwordChangeRequired)
                        {
                            context.Fail("Credentials changed.");
                        }

                        if (!sessionActive)
                            context.Fail("Session expired or revoked.");
                    }
                };
            });

        services.AddAuthorization(options =>
        {
            options.DefaultPolicy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .RequireRole(Roles.Admin, Roles.Manager, Roles.Technician)
                .RequireClaim("pwd_change", "false")
                .Build();

            options.FallbackPolicy = options.DefaultPolicy;

            options.AddPolicy(Permissions.AccountAccess, policy =>
                policy.RequireAuthenticatedUser()
                    .RequireRole(
                        Roles.Admin, Roles.Manager, Roles.Technician));

            options.AddPolicy(Permissions.ManageStaff, policy =>
                policy.RequireRole(Roles.Admin)
                    .RequireClaim("pwd_change", "false"));

            options.AddPolicy(Permissions.ViewRecords, policy =>
                policy.RequireRole(
                        Roles.Admin, Roles.Manager, Roles.Technician)
                    .RequireClaim("pwd_change", "false"));

            options.AddPolicy(Permissions.ManageRecords, policy =>
                policy.RequireRole(Roles.Admin, Roles.Manager)
                    .RequireClaim("pwd_change", "false"));

            options.AddPolicy(Permissions.PerformInspections, policy =>
                policy.RequireRole(
                        Roles.Admin, Roles.Manager, Roles.Technician)
                    .RequireClaim("pwd_change", "false"));

            options.AddPolicy(Permissions.ManageInventory, policy =>
                policy.RequireRole(Roles.Admin, Roles.Manager)
                    .RequireClaim("pwd_change", "false"));

            options.AddPolicy(Permissions.ViewReports, policy =>
                policy.RequireRole(Roles.Admin, Roles.Manager)
                    .RequireClaim("pwd_change", "false"));
            options.AddPolicy(Permissions.ViewAuditLogs, policy =>
                policy.RequireAuthenticatedUser()
        .RequireRole(Roles.Admin)
        .RequireClaim("pwd_change", "false"));
        });

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode =
                StatusCodes.Status429TooManyRequests;

            options.AddPolicy("login", context =>
                RateLimitPartition.GetFixedWindowLimiter(
                    context.Connection.RemoteIpAddress?.ToString()
                        ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 10,
                        Window = TimeSpan.FromMinutes(1),
                        QueueLimit = 0,
                        AutoReplenishment = true
                    }));

            options.AddPolicy("refresh", context =>
                RateLimitPartition.GetFixedWindowLimiter(
                    context.Connection.RemoteIpAddress?.ToString()
                        ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 30,
                        Window = TimeSpan.FromMinutes(1),
                        QueueLimit = 0,
                        AutoReplenishment = true
                    }));
        });

        return services;
    }
}