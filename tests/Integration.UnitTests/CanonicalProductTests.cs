using Integration.Domain.Entities;
using Integration.Domain.Exceptions;

namespace Integration.UnitTests;

public sealed class CanonicalProductTests
{
    [Fact]
    public void Create_RequiresSku()
    {
        var exception = Assert.Throws<DomainException>(() =>
            CanonicalProduct.Create(" ", "Aurora desk lamp", 10m, "GBP", "mock-products", DateTimeOffset.UtcNow));

        Assert.Equal("A product SKU is required.", exception.Message);
    }

    [Fact]
    public void Create_NormalisesCurrency()
    {
        var product = CanonicalProduct.Create("AUR-100", "Aurora desk lamp", 48.50m, "gbp", "mock-products", DateTimeOffset.UtcNow);

        Assert.Equal("GBP", product.Currency);
        Assert.Equal("AUR-100", product.Sku);
    }
}
