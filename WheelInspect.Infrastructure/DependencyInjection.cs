using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WheelInspect.Application.Interfaces;
using WheelInspect.Infrastructure.Authentication;
using WheelInspect.Infrastructure.Persistence;
using WheelInspect.Infrastructure.Repositories;

namespace WheelInspect.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString =
            configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Database connection string is missing.");

        services.AddDbContext<WheelInspectDbContext>(options =>
            options.UseSqlServer(connectionString));
        services.AddScoped<IUnitOfWork>(provider =>
    provider.GetRequiredService<WheelInspectDbContext>());

        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IVehicleRepository, VehicleRepository>();
        services.AddScoped<IWheelRepository, WheelRepository>();
        services.AddScoped<IInspectionRepository, InspectionRepository>();
        services.AddScoped<IAuditLogReader, AuditLogReader>();
        services.AddScoped<IAuditLogWriter, AuditLogWriter>();
        //auth
        services.AddIdentityCore<ApplicationUser>(options =>
        {
            options.Password.RequiredLength = 12;
            options.Password.RequireDigit = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireNonAlphanumeric = true;

            options.User.RequireUniqueEmail = true;

            options.Lockout.AllowedForNewUsers = true;
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.DefaultLockoutTimeSpan =
                TimeSpan.FromMinutes(15);
        })
.AddRoles<IdentityRole<Guid>>()
.AddEntityFrameworkStores<WheelInspectDbContext>()
.AddSignInManager()
.AddDefaultTokenProviders();

        //authentication service
        services.AddScoped<
    IStaffAuthenticationService,
    StaffAuthenticationService>();

        //staff 
        services.AddScoped<IStaffManagementService, StaffManagementService>();

        return services;
    }
}