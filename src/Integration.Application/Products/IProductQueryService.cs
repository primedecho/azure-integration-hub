namespace Integration.Application.Products;

public interface IProductQueryService
{
    Task<IReadOnlyList<ProductDto>> ListAsync(CancellationToken cancellationToken = default);
}
