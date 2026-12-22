using Integration.Application.Jobs;
using Integration.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Integration.Infrastructure.Persistence;

public sealed class EfIntegrationJobStore : IIntegrationJobStore
{
    private readonly IntegrationDbContext _dbContext;

    public EfIntegrationJobStore(IntegrationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(IntegrationJob job, CancellationToken cancellationToken = default)
    {
        _dbContext.Jobs.Add(job);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task<IntegrationJob?> GetAsync(Guid id, CancellationToken cancellationToken = default) =>
        _dbContext.Jobs.FirstOrDefaultAsync(job => job.Id == id, cancellationToken);

    public async Task<IReadOnlyList<IntegrationJob>> ListAsync(CancellationToken cancellationToken = default) =>
        await _dbContext.Jobs
            .OrderByDescending(job => job.CreatedAtUtc)
            .ToListAsync(cancellationToken);

    public async Task<IntegrationJob?> ClaimNextPendingAsync(CancellationToken cancellationToken = default)
    {
        var job = await _dbContext.Jobs
            .Where(item => item.Status == IntegrationJobStatus.Pending)
            .OrderBy(item => item.CreatedAtUtc)
            .FirstOrDefaultAsync(cancellationToken);

        if (job is null)
        {
            return null;
        }

        job.MarkRunning(DateTimeOffset.UtcNow);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return job;
    }

    public async Task UpdateAsync(IntegrationJob job, CancellationToken cancellationToken = default)
    {
        _dbContext.Jobs.Update(job);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
