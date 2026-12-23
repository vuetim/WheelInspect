using Microsoft.Extensions.DependencyInjection;
using WheelInspect.Application.Features.Customers.Commands;
using WheelInspect.Application.Features.Customers.Queries;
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

        return services;
    }
}