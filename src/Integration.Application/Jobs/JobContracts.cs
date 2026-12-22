namespace Integration.Application.Jobs;

public sealed record CreateProductSyncRequest(string? ConnectorName);

public sealed record IntegrationJobDto(
    Guid Id,
    string JobType,
    string ConnectorName,
    string CorrelationId,
    string Status,
    int RecordsProcessed,
    string? Error,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset? StartedAtUtc,
    DateTimeOffset? CompletedAtUtc);

public sealed record ConnectorDto(string Name, string DisplayName);
