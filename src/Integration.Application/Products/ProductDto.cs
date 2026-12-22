namespace Integration.Application.Products;

public sealed record ProductDto(
    Guid Id,
    string Sku,
    string Name,
    decimal UnitPrice,
    string Currency,
    string SourceSystem,
    DateTimeOffset RetrievedAtUtc,
    DateTimeOffset UpdatedAtUtc);
