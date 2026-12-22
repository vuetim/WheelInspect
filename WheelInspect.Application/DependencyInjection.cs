using Microsoft.Extensions.DependencyInjection;
using WheelInspect.Application.Features.Customers.Commands;
using WheelInspect.Application.Features.Customers.Queries;

namespace WheelInspect.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<CreateCustomerCommandHandler>();
        services.AddScoped<GetCustomerByIdQueryHandler>();

        return services;
    }
}