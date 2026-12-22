using Integration.Application;
using Integration.Connectors;
using Integration.Infrastructure;
using Integration.Infrastructure.Observability;
using Integration.Infrastructure.Persistence;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddJsonConsole();

builder.Services.AddApplication();
builder.Services.AddConnectors();
builder.Services.AddInfrastructure(builder.Configuration, builder.Environment);
builder.Services.AddIntegrationProcessing();
builder.Services.AddHealthChecks()
    .AddCheck("self", () => HealthCheckResult.Healthy(), tags: ["live"])
    .AddDbContextCheck<IntegrationDbContext>("database", tags: ["ready"]);

builder.AddHubObservability("Integration.Worker");

var app = builder.Build();

app.MapGet("/", () => Results.Ok(new
{
    name = "Azure Integration Hub Worker",
    status = "Processing local integration jobs"
}));
app.MapHealthChecks("/health", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("live")
});
app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready") || check.Tags.Contains("live")
});

var logger = app.Services.GetRequiredService<ILoggerFactory>().CreateLogger("Integration.Worker");
await DatabaseInitializer.InitialiseAsync(app.Services, app.Environment, logger);

app.Run();
