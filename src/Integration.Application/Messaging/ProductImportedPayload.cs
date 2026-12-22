namespace Integration.Application.Messaging;

public sealed record ProductImportedPayload(
    string Sku,
    string Name,
    decimal UnitPrice,
    string Currency,
    string SourceSystem,
    DateTimeOffset RetrievedAtUtc);
