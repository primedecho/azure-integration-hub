using Integration.Domain.Exceptions;

namespace Integration.Domain.Entities;

public enum IntegrationJobStatus
{
    Pending = 0,
    Running = 1,
    Succeeded = 2,
    Failed = 3
}

public sealed class IntegrationJob
{
    private IntegrationJob()
    {
        JobType = string.Empty;
        ConnectorName = string.Empty;
        CorrelationId = string.Empty;
    }

    public Guid Id { get; private set; }

    public string JobType { get; private set; }

    public string ConnectorName { get; private set; }

    public string CorrelationId { get; private set; }

    public IntegrationJobStatus Status { get; private set; }

    public int RecordsProcessed { get; private set; }

    public string? Error { get; private set; }

    public DateTimeOffset CreatedAtUtc { get; private set; }

    public DateTimeOffset? StartedAtUtc { get; private set; }

    public DateTimeOffset? CompletedAtUtc { get; private set; }

    public static IntegrationJob Create(string jobType, string connectorName, DateTimeOffset createdAtUtc)
    {
        if (string.IsNullOrWhiteSpace(jobType))
        {
            throw new DomainException("A job type is required.");
        }

        if (string.IsNullOrWhiteSpace(connectorName))
        {
            throw new DomainException("A connector name is required.");
        }

        return new IntegrationJob
        {
            Id = Guid.NewGuid(),
            JobType = jobType.Trim(),
            ConnectorName = connectorName.Trim(),
            CorrelationId = Guid.NewGuid().ToString("N"),
            Status = IntegrationJobStatus.Pending,
            CreatedAtUtc = createdAtUtc
        };
    }

    public void MarkRunning(DateTimeOffset startedAtUtc)
    {
        if (Status != IntegrationJobStatus.Pending)
        {
            throw new DomainException("Only a pending job can start.");
        }

        Status = IntegrationJobStatus.Running;
        StartedAtUtc = startedAtUtc;
        Error = null;
    }

    public void MarkSucceeded(int recordsProcessed, DateTimeOffset completedAtUtc)
    {
        if (Status != IntegrationJobStatus.Running)
        {
            throw new DomainException("Only a running job can succeed.");
        }

        Status = IntegrationJobStatus.Succeeded;
        RecordsProcessed = recordsProcessed;
        CompletedAtUtc = completedAtUtc;
        Error = null;
    }

    public void MarkFailed(string error, DateTimeOffset completedAtUtc)
    {
        if (Status is not (IntegrationJobStatus.Pending or IntegrationJobStatus.Running))
        {
            throw new DomainException("Only a pending or running job can fail.");
        }

        Status = IntegrationJobStatus.Failed;
        Error = string.IsNullOrWhiteSpace(error) ? "The job failed." : error.Trim();
        CompletedAtUtc = completedAtUtc;
    }
}
