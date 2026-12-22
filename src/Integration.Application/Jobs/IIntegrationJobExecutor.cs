using Integration.Domain.Entities;

namespace Integration.Application.Jobs;

public sealed record JobExecutionResult(int RecordsProcessed);

public interface IIntegrationJobExecutor
{
    string JobType { get; }

    Task<JobExecutionResult> ExecuteAsync(IntegrationJob job, CancellationToken cancellationToken = default);
}
