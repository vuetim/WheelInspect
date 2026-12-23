using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WheelInspect.Application.Constants;
using WheelInspect.Infrastructure.Persistence;

namespace WheelInspect.Infrastructure.Authentication;

public static class IdentitySeeder
{
    public static async Task SeedAdminAsync(
        IServiceProvider services,
        IConfiguration configuration)
    {
        await using var scope = services.CreateAsyncScope();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();

        var roleManager = scope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole<Guid>>>();

        var context = scope.ServiceProvider
            .GetRequiredService<WheelInspectDbContext>();

        var email = configuration["Bootstrap:Email"]
            ?? throw new InvalidOperationException("Admin email missing.");

        email = email.Trim();

        await using var transaction =
            await context.Database.BeginTransactionAsync();

        string[] roles =
        [
            Roles.Admin,
            Roles.Manager,
            Roles.Technician
        ];

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                EnsureSuccess(await roleManager.CreateAsync(
                    new IdentityRole<Guid>(role)));
            }
        }

        var existingUser = await userManager.FindByEmailAsync(email);

        if (existingUser is not null)
        {
            if (!await userManager.IsInRoleAsync(existingUser, Roles.Admin))
            {
                throw new InvalidOperationException(
                    "Existing user is not an administrator.");
            }

            await transaction.CommitAsync();
            return;
        }

        var admins = await userManager.GetUsersInRoleAsync(Roles.Admin);

        if (admins.Count > 0)
            throw new InvalidOperationException(
                "An administrator already exists.");

        var password = configuration["Bootstrap:Password"]
            ?? throw new InvalidOperationException("Admin password missing.");

        var admin = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            FirstName = "System",
            LastName = "Administrator",
            IsActive = true
        };

        EnsureSuccess(await userManager.CreateAsync(admin, password));
        EnsureSuccess(await userManager.AddToRoleAsync(admin, Roles.Admin));

        await transaction.CommitAsync();
    }

    private static void EnsureSuccess(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join(", ", result.Errors.Select(x => x.Description)));
        }
    }
}