using Integration.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Integration.Application.Jobs;

public interface IIntegrationJobRunner
{
    Task<bool> RunNextAsync(CancellationToken cancellationToken = default);
}

public sealed class IntegrationJobRunner : IIntegrationJobRunner
{
    private readonly IIntegrationJobStore _jobStore;
    private readonly IEnumerable<IIntegrationJobExecutor> _executors;
    private readonly ILogger<IntegrationJobRunner> _logger;

    public IntegrationJobRunner(
        IIntegrationJobStore jobStore,
        IEnumerable<IIntegrationJobExecutor> executors,
        ILogger<IntegrationJobRunner> logger)
    {
        _jobStore = jobStore;
        _executors = executors;
        _logger = logger;
    }

    public async Task<bool> RunNextAsync(CancellationToken cancellationToken = default)
    {
        var job = await _jobStore.ClaimNextPendingAsync(cancellationToken);
        if (job is null)
        {
            return false;
        }

        var executor = _executors.FirstOrDefault(item =>
            string.Equals(item.JobType, job.JobType, StringComparison.OrdinalIgnoreCase));

        if (executor is null)
        {
            job.MarkFailed($"No executor is registered for job type '{job.JobType}'.", DateTimeOffset.UtcNow);
            await _jobStore.UpdateAsync(job, cancellationToken);
            return true;
        }

        try
        {
            var result = await executor.ExecuteAsync(job, cancellationToken);
            job.MarkSucceeded(result.RecordsProcessed, DateTimeOffset.UtcNow);
            await _jobStore.UpdateAsync(job, cancellationToken);
            _logger.LogInformation(
                "Completed integration job {JobId} for connector {ConnectorName} with {RecordCount} records.",
                job.Id,
                job.ConnectorName,
                result.RecordsProcessed);
        }
        catch (Exception exception)
        {
            job.MarkFailed(exception.Message, DateTimeOffset.UtcNow);
            await _jobStore.UpdateAsync(job, cancellationToken);
            _logger.LogError(exception, "Integration job {JobId} failed.", job.Id);
        }

        return true;
    }
}
