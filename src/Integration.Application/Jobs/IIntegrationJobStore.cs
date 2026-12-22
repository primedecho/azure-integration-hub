using Integration.Domain.Entities;

namespace Integration.Application.Jobs;

public interface IIntegrationJobStore
{
    Task AddAsync(IntegrationJob job, CancellationToken cancellationToken = default);

    Task<IntegrationJob?> GetAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<IntegrationJob>> ListAsync(CancellationToken cancellationToken = default);

    Task<IntegrationJob?> ClaimNextPendingAsync(CancellationToken cancellationToken = default);

    Task UpdateAsync(IntegrationJob job, CancellationToken cancellationToken = default);
}
