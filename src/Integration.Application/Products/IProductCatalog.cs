using Integration.Domain.Entities;

namespace Integration.Application.Products;

public interface IProductCatalog
{
    Task UpsertAsync(CanonicalProduct product, CancellationToken cancellationToken = default);

    Task<CanonicalProduct?> FindAsync(string sourceSystem, string sku, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CanonicalProduct>> ListAsync(CancellationToken cancellationToken = default);
}
