using System.Text.Json;
using Integration.Application.Jobs;
using Integration.Application.Products;
using Integration.Domain.Entities;

namespace Integration.Application.Messaging;

public sealed class ProductImportedProcessor : IMessageProcessor
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    private readonly IProductCatalog _productCatalog;

    public ProductImportedProcessor(IProductCatalog productCatalog)
    {
        _productCatalog = productCatalog;
    }

    public bool CanProcess(string messageType) =>
        string.Equals(messageType, ProductSyncJobExecutor.ProductImportedMessageType, StringComparison.OrdinalIgnoreCase);

    public async Task ProcessAsync(IntegrationMessage message, CancellationToken cancellationToken = default)
    {
        var payload = JsonSerializer.Deserialize<ProductImportedPayload>(message.PayloadJson, SerializerOptions)
            ?? throw new InvalidOperationException("The product payload could not be read.");

        var existing = await _productCatalog.FindAsync(payload.SourceSystem, payload.Sku, cancellationToken);
        if (existing is null)
        {
            var created = CanonicalProduct.Create(
                payload.Sku,
                payload.Name,
                payload.UnitPrice,
                payload.Currency,
                payload.SourceSystem,
                payload.RetrievedAtUtc);
            await _productCatalog.UpsertAsync(created, cancellationToken);
            return;
        }

        existing.UpdateFromSource(payload.Name, payload.UnitPrice, payload.Currency, payload.RetrievedAtUtc);
        await _productCatalog.UpsertAsync(existing, cancellationToken);
    }
}
