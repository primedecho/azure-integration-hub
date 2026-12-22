namespace Integration.Application.Connectors;

public sealed record ExternalProductRecord(
    string Sku,
    string Name,
    decimal UnitPrice,
    string Currency,
    string SourceSystem,
    DateTimeOffset RetrievedAtUtc);
