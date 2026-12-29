using Microsoft.Extensions.DependencyInjection;
using WheelInspect.Application.Features.AuditLogs.Queries;
using WheelInspect.Application.Features.Auth.Commands;
using WheelInspect.Application.Features.Auth.Queries;
using WheelInspect.Application.Features.Customers.Commands;
using WheelInspect.Application.Features.Customers.Queries;
using WheelInspect.Application.Features.Inspections.Commands;
using WheelInspect.Application.Features.Inspections.Queries;
using WheelInspect.Application.Features.Staff.Commands;
using WheelInspect.Application.Features.Staff.Queries;
using WheelInspect.Application.Features.Vehicles.Commands;
using WheelInspect.Application.Features.Vehicles.Queries;
using WheelInspect.Application.Features.Wheels.Commands;
using WheelInspect.Application.Features.Wheels.Queries;

namespace WheelInspect.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<CreateCustomerCommandHandler>();
        services.AddScoped<GetCustomerByIdQueryHandler>();
        services.AddScoped<CreateVehicleCommandHandler>();
        services.AddScoped<GetVehicleByIdQueryHandler>();
        services.AddScoped<GetVehiclesByCustomerQueryHandler>();
        services.AddScoped<CreateWheelCommandHandler>();

        services.AddScoped<UpdateWheelCommandHandler>();
        services.AddScoped<GetWheelByIdQueryHandler>();
        services.AddScoped<GetWheelsByVehicleQueryHandler>();
        services.AddScoped<LoginCommandHandler>();
        services.AddScoped<RefreshTokenCommandHandler>();
        services.AddScoped<LogoutCommandHandler>();
        services.AddScoped<CreateStaffCommandHandler>();
        services.AddScoped<DeactivateStaffCommandHandler>();
        services.AddScoped<GetStaffByIdQueryHandler>();
        services.AddScoped<GetStaffQueryHandler>();
        services.AddScoped<ChangePasswordCommandHandler>();
        services.AddScoped<GetCurrentUserQueryHandler>();
        services.AddScoped<UpdateStaffCommandHandler>();
        services.AddScoped<ActivateStaffCommandHandler>();
        services.AddScoped<ResetStaffPasswordCommandHandler>();
        services.AddScoped<GetAuditLogsQueryHandler>();
        services.AddScoped<CreateInspectionCommandHandler>();
        services.AddScoped<GetInspectionByIdQueryHandler>();
        services.AddScoped<ConfirmInspectionCommandHandler>();
        return services;
    }
}