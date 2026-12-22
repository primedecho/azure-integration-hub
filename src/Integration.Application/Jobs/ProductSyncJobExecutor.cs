using System.Text.Json;
using Integration.Application.Connectors;
using Integration.Application.Messaging;
using Integration.Domain.Entities;

namespace Integration.Application.Jobs;

public sealed class ProductSyncJobExecutor : IIntegrationJobExecutor
{
    public const string ProductImportedMessageType = "product.imported";

    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    private readonly IConnectorRegistry _connectorRegistry;
    private readonly IMessageBus _messageBus;

    public ProductSyncJobExecutor(IConnectorRegistry connectorRegistry, IMessageBus messageBus)
    {
        _connectorRegistry = connectorRegistry;
        _messageBus = messageBus;
    }

    public string JobType => IntegrationJobService.ProductSyncJobType;

    public async Task<JobExecutionResult> ExecuteAsync(IntegrationJob job, CancellationToken cancellationToken = default)
    {
        var connector = _connectorRegistry.GetRequired(job.ConnectorName);
        var products = await connector.GetProductsAsync(cancellationToken);

        foreach (var product in products)
        {
            var payload = new ProductImportedPayload(
                product.Sku,
                product.Name,
                product.UnitPrice,
                product.Currency,
                product.SourceSystem,
                product.RetrievedAtUtc);

            var message = IntegrationMessage.Create(
                ProductImportedMessageType,
                JsonSerializer.Serialize(payload, SerializerOptions),
                job.CorrelationId,
                $"{ProductImportedMessageType}:{job.Id}:{product.SourceSystem}:{product.Sku}",
                DateTimeOffset.UtcNow);

            await _messageBus.PublishAsync(message, cancellationToken);
        }

        return new JobExecutionResult(products.Count);
    }
}
