using WheelInspect.Api.Extensions;
using WheelInspect.Api.Middleware;
using WheelInspect.Api.Services;
using WheelInspect.Application;
using WheelInspect.Application.Interfaces;
using WheelInspect.Infrastructure;
using WheelInspect.Infrastructure.Authentication;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddWheelInspectSecurity(builder.Configuration);
builder.Services.AddWheelInspectOpenApi();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, HttpCurrentUser>();

var app = builder.Build();

//admin seed

if (builder.Configuration.GetValue<bool>("seed-admin"))
{
    await IdentitySeeder.SeedAdminAsync(
        app.Services,
        app.Configuration);

    Console.WriteLine("Administrator initialized successfully.");
    return;
}

app.UseExceptionHandler();
app.UseHttpsRedirection();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "WheelInspect API v1");
    });
}

app.UseRouting();
app.UseAuthentication();
app.UseRateLimiter();
app.UseAuthorization();

app.MapControllers();

app.Run();