namespace Integration.Application.Jobs;

public interface IIntegrationJobService
{
    Task<IntegrationJobDto> EnqueueProductSyncAsync(string? connectorName, CancellationToken cancellationToken = default);

    Task<IntegrationJobDto> GetAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<IntegrationJobDto>> ListAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ConnectorDto>> ListConnectorsAsync(CancellationToken cancellationToken = default);
}
