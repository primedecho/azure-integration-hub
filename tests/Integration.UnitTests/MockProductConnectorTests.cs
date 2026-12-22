using Integration.Connectors.Mock;

namespace Integration.UnitTests;

public sealed class MockProductConnectorTests
{
    [Fact]
    public async Task GetProductsAsync_ReturnsFictionalCatalogue()
    {
        var connector = new MockProductConnector();

        var products = await connector.GetProductsAsync();

        Assert.Equal(MockProductConnector.ConnectorName, connector.Name);
        Assert.Equal(3, products.Count);
        Assert.All(products, product => Assert.Equal(MockProductConnector.ConnectorName, product.SourceSystem));
        Assert.Contains(products, product => product.Sku == "AUR-100");
    }
}
