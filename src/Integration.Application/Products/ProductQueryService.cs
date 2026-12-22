namespace Integration.Application.Products;

public sealed class ProductQueryService : IProductQueryService
{
    private readonly IProductCatalog _productCatalog;

    public ProductQueryService(IProductCatalog productCatalog)
    {
        _productCatalog = productCatalog;
    }

    public async Task<IReadOnlyList<ProductDto>> ListAsync(CancellationToken cancellationToken = default)
    {
        var products = await _productCatalog.ListAsync(cancellationToken);
        return products
            .Select(product => new ProductDto(
                product.Id,
                product.Sku,
                product.Name,
                product.UnitPrice,
                product.Currency,
                product.SourceSystem,
                product.RetrievedAtUtc,
                product.UpdatedAtUtc))
            .ToArray();
    }
}
