using Integration.Application.Common;
using Integration.Application.Connectors;
using Integration.Domain.Entities;

namespace Integration.Application.Jobs;

public sealed class IntegrationJobService : IIntegrationJobService
{
    public const string ProductSyncJobType = "product-sync";
    public const string DefaultConnectorName = "mock-products";

    private readonly IIntegrationJobStore _jobStore;
    private readonly IConnectorRegistry _connectorRegistry;

    public IntegrationJobService(IIntegrationJobStore jobStore, IConnectorRegistry connectorRegistry)
    {
        _jobStore = jobStore;
        _connectorRegistry = connectorRegistry;
    }

    public async Task<IntegrationJobDto> EnqueueProductSyncAsync(string? connectorName, CancellationToken cancellationToken = default)
    {
        var name = string.IsNullOrWhiteSpace(connectorName) ? DefaultConnectorName : connectorName.Trim();
        _ = _connectorRegistry.GetRequired(name);

        var job = IntegrationJob.Create(ProductSyncJobType, name, DateTimeOffset.UtcNow);
        await _jobStore.AddAsync(job, cancellationToken);
        return Map(job);
    }

    public async Task<IntegrationJobDto> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var job = await _jobStore.GetAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Job '{id}' was not found.");
        return Map(job);
    }

    public async Task<IReadOnlyList<IntegrationJobDto>> ListAsync(CancellationToken cancellationToken = default)
    {
        var jobs = await _jobStore.ListAsync(cancellationToken);
        return jobs.Select(Map).ToArray();
    }

    public Task<IReadOnlyList<ConnectorDto>> ListConnectorsAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<ConnectorDto> connectors = _connectorRegistry.List()
            .Select(connector => new ConnectorDto(connector.Name, connector.DisplayName))
            .ToArray();
        return Task.FromResult(connectors);
    }

    internal static IntegrationJobDto Map(IntegrationJob job) =>
        new(
            job.Id,
            job.JobType,
            job.ConnectorName,
            job.CorrelationId,
            job.Status.ToString(),
            job.RecordsProcessed,
            job.Error,
            job.CreatedAtUtc,
            job.StartedAtUtc,
            job.CompletedAtUtc);
}
