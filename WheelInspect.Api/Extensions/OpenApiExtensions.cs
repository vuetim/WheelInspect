using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi;

namespace WheelInspect.Api.Extensions;

public static class OpenApiExtensions
{
    public static IServiceCollection AddWheelInspectOpenApi(
        this IServiceCollection services)
    {
        services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer(
                (document, context, cancellationToken) =>
                {
                    document.Components ??= new OpenApiComponents();

                    document.Components.SecuritySchemes ??=
                        new Dictionary<string, IOpenApiSecurityScheme>();

                    document.Components.SecuritySchemes["Bearer"] =
                        new OpenApiSecurityScheme
                        {
                            Type = SecuritySchemeType.Http,
                            Scheme = "bearer",
                            BearerFormat = "JWT"
                        };

                    document.Security =
                    [
                        new OpenApiSecurityRequirement
                        {
                            [new OpenApiSecuritySchemeReference(
                                "Bearer", document)] = []
                        }
                    ];

                    return Task.CompletedTask;
                });

            options.AddOperationTransformer(
                (operation, context, cancellationToken) =>
                {
                    if (context.Description.ActionDescriptor
                        .EndpointMetadata
                        .OfType<IAllowAnonymous>()
                        .Any())
                    {
                        operation.Security = [];
                    }

                    return Task.CompletedTask;
                });
        });

        return services;
    }
}