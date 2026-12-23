using Microsoft.Extensions.DependencyInjection;
using WheelInspect.Application.Features.Customers.Commands;
using WheelInspect.Application.Features.Customers.Queries;
using WheelInspect.Application.Features.Vehicles.Commands;
using WheelInspect.Application.Features.Vehicles.Queries;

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

        return services;
    }
}