namespace Integration.Application.Connectors;

public interface IConnectorRegistry
{
    IReadOnlyList<IExternalSystemConnector> List();

    IExternalSystemConnector GetRequired(string name);
}
