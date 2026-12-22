using Integration.Application.Jobs;
using Integration.Application.Messaging;
using Integration.Application.Products;
using Microsoft.Extensions.DependencyInjection;

namespace Integration.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IIntegrationJobService, IntegrationJobService>();
        services.AddScoped<IProductQueryService, ProductQueryService>();
        services.AddScoped<IIntegrationJobExecutor, ProductSyncJobExecutor>();
        services.AddScoped<IIntegrationJobRunner, IntegrationJobRunner>();
        services.AddScoped<IMessageProcessor, ProductImportedProcessor>();
        services.AddScoped<IMessageDispatchService, MessageDispatchService>();
        return services;
    }
}
