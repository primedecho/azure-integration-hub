using Integration.Application.Jobs;
using Integration.Application.Messaging;
using Integration.Application.Products;
using Integration.Infrastructure.Hosting;
using Integration.Infrastructure.Messaging;
using Integration.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Integration.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        var connectionString = configuration.GetConnectionString("Integration")
            ?? "Server=localhost,14335;Database=IntegrationHub;User Id=sa;Password=Your_password123;TrustServerCertificate=True;Encrypt=True";

        services.AddDbContext<IntegrationDbContext>(options =>
        {
            if (environment.IsEnvironment("Testing"))
            {
                options.UseInMemoryDatabase("IntegrationHubTests");
            }
            else
            {
                options.UseSqlServer(connectionString);
            }
        });

        services.AddScoped<IIntegrationJobStore, EfIntegrationJobStore>();
        services.AddScoped<IProductCatalog, EfProductCatalog>();

        if (environment.IsEnvironment("Testing"))
        {
            services.AddSingleton<IMessageBus, InMemoryMessageBus>();
        }
        else
        {
            services.AddScoped<IMessageBus, SqlMessageBus>();
        }

        return services;
    }

    public static IServiceCollection AddIntegrationProcessing(this IServiceCollection services)
    {
        services.AddHostedService<JobPollingWorker>();
        services.AddHostedService<MessageProcessingWorker>();
        return services;
    }
}
