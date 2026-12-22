using Integration.Application.Connectors;

namespace Integration.Connectors.Mock;

public sealed class MockProductConnector : IExternalSystemConnector
{
    public const string ConnectorName = "mock-products";

    public string Name => ConnectorName;

    public string DisplayName => "Fictional product catalogue";

    public Task<IReadOnlyList<ExternalProductRecord>> GetProductsAsync(CancellationToken cancellationToken = default)
    {
        var retrievedAtUtc = DateTimeOffset.UtcNow;
        IReadOnlyList<ExternalProductRecord> products =
        [
            new("AUR-100", "Aurora desk lamp", 48.50m, "GBP", ConnectorName, retrievedAtUtc),
            new("AUR-210", "Northline packing tape", 6.20m, "GBP", ConnectorName, retrievedAtUtc),
            new("AUR-330", "Harbour ceramic mug", 12.00m, "GBP", ConnectorName, retrievedAtUtc)
        ];

        return Task.FromResult(products);
    }
}
