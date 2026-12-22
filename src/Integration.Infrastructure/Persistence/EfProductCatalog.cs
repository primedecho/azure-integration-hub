using Integration.Application.Products;
using Integration.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Integration.Infrastructure.Persistence;

public sealed class EfProductCatalog : IProductCatalog
{
    private readonly IntegrationDbContext _dbContext;

    public EfProductCatalog(IntegrationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task UpsertAsync(CanonicalProduct product, CancellationToken cancellationToken = default)
    {
        var existing = await _dbContext.Products.FirstOrDefaultAsync(
            item => item.Id == product.Id,
            cancellationToken);

        if (existing is null)
        {
            _dbContext.Products.Add(product);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task<CanonicalProduct?> FindAsync(string sourceSystem, string sku, CancellationToken cancellationToken = default) =>
        _dbContext.Products.FirstOrDefaultAsync(
            product => product.SourceSystem == sourceSystem && product.Sku == sku,
            cancellationToken);

    public async Task<IReadOnlyList<CanonicalProduct>> ListAsync(CancellationToken cancellationToken = default) =>
        await _dbContext.Products
            .OrderBy(product => product.Sku)
            .ToListAsync(cancellationToken);
}
