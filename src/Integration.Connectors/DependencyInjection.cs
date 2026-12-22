using Integration.Application.Connectors;
using Integration.Connectors.Mock;
using Microsoft.Extensions.DependencyInjection;

namespace Integration.Connectors;

public static class DependencyInjection
{
    public static IServiceCollection AddConnectors(this IServiceCollection services)
    {
        services.AddSingleton<IExternalSystemConnector, MockProductConnector>();
        services.AddSingleton<IConnectorRegistry, ConnectorRegistry>();
        return services;
    }
}
