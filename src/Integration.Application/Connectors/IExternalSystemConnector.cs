namespace Integration.Application.Connectors;

public interface IExternalSystemConnector
{
    string Name { get; }

    string DisplayName { get; }

    Task<IReadOnlyList<ExternalProductRecord>> GetProductsAsync(CancellationToken cancellationToken = default);
}
