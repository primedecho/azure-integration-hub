using Integration.Domain.Exceptions;

namespace Integration.Domain.Entities;

public sealed class CanonicalProduct
{
    private CanonicalProduct()
    {
        Sku = string.Empty;
        Name = string.Empty;
        Currency = string.Empty;
        SourceSystem = string.Empty;
    }

    public Guid Id { get; private set; }

    public string Sku { get; private set; }

    public string Name { get; private set; }

    public decimal UnitPrice { get; private set; }

    public string Currency { get; private set; }

    public string SourceSystem { get; private set; }

    public DateTimeOffset RetrievedAtUtc { get; private set; }

    public DateTimeOffset UpdatedAtUtc { get; private set; }

    public static CanonicalProduct Create(
        string sku,
        string name,
        decimal unitPrice,
        string currency,
        string sourceSystem,
        DateTimeOffset retrievedAtUtc)
    {
        var product = new CanonicalProduct
        {
            Id = Guid.NewGuid()
        };
        product.Apply(sku, name, unitPrice, currency, sourceSystem, retrievedAtUtc);
        return product;
    }

    public void UpdateFromSource(
        string name,
        decimal unitPrice,
        string currency,
        DateTimeOffset retrievedAtUtc)
    {
        Apply(Sku, name, unitPrice, currency, SourceSystem, retrievedAtUtc);
    }

    private void Apply(
        string sku,
        string name,
        decimal unitPrice,
        string currency,
        string sourceSystem,
        DateTimeOffset retrievedAtUtc)
    {
        if (string.IsNullOrWhiteSpace(sku))
        {
            throw new DomainException("A product SKU is required.");
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("A product name is required.");
        }

        if (unitPrice < 0)
        {
            throw new DomainException("A product unit price cannot be negative.");
        }

        if (string.IsNullOrWhiteSpace(currency) || currency.Trim().Length != 3)
        {
            throw new DomainException("A three-letter currency code is required.");
        }

        if (string.IsNullOrWhiteSpace(sourceSystem))
        {
            throw new DomainException("A source system name is required.");
        }

        Sku = sku.Trim();
        Name = name.Trim();
        UnitPrice = unitPrice;
        Currency = currency.Trim().ToUpperInvariant();
        SourceSystem = sourceSystem.Trim();
        RetrievedAtUtc = retrievedAtUtc;
        UpdatedAtUtc = DateTimeOffset.UtcNow;
    }
}
