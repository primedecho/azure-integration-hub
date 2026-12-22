using Integration.Application.Common;
using Integration.Application.Connectors;

namespace Integration.Connectors;

public sealed class ConnectorRegistry : IConnectorRegistry
{
    private readonly IReadOnlyDictionary<string, IExternalSystemConnector> _connectors;

    public ConnectorRegistry(IEnumerable<IExternalSystemConnector> connectors)
    {
        _connectors = connectors.ToDictionary(connector => connector.Name, StringComparer.OrdinalIgnoreCase);
    }

    public IReadOnlyList<IExternalSystemConnector> List() => _connectors.Values.ToArray();

    public IExternalSystemConnector GetRequired(string name)
    {
        if (_connectors.TryGetValue(name, out var connector))
        {
            return connector;
        }

        throw new NotFoundException($"Connector '{name}' is not registered.");
    }
}
