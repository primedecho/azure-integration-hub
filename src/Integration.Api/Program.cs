using Integration.Api.Middleware;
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

if (builder.Environment.IsEnvironment("Testing") || builder.Configuration.GetValue("Processing:Enabled", false))
{
    builder.Services.AddIntegrationProcessing();
}

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks()
    .AddCheck("self", () => HealthCheckResult.Healthy(), tags: ["live"])
    .AddDbContextCheck<IntegrationDbContext>("database", tags: ["ready"]);

builder.AddHubObservability("Integration.Api");

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

if (!app.Environment.IsEnvironment("Testing"))
{
    app.UseHttpsRedirection();
}

app.MapControllers();
app.MapGet("/", () => Results.Ok(new
{
    name = "Azure Integration Hub",
    status = "Local learning shell",
    documentation = "See README.md. Full Azure integrations are not implemented yet."
}));
app.MapHealthChecks("/health", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("live")
});
app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready") || check.Tags.Contains("live")
});

var logger = app.Services.GetRequiredService<ILoggerFactory>().CreateLogger("Integration.Api");
await DatabaseInitializer.InitialiseAsync(app.Services, app.Environment, logger);

app.Run();

public partial class Program;
