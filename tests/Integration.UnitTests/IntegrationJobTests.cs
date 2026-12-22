using Integration.Domain.Entities;
using Integration.Domain.Exceptions;

namespace Integration.UnitTests;

public sealed class IntegrationJobTests
{
    [Fact]
    public void Job_MovesFromPendingToSucceeded()
    {
        var job = IntegrationJob.Create("product-sync", "mock-products", DateTimeOffset.UtcNow);

        job.MarkRunning(DateTimeOffset.UtcNow);
        job.MarkSucceeded(3, DateTimeOffset.UtcNow);

        Assert.Equal(IntegrationJobStatus.Succeeded, job.Status);
        Assert.Equal(3, job.RecordsProcessed);
    }

    [Fact]
    public void Job_CannotSucceedBeforeRunning()
    {
        var job = IntegrationJob.Create("product-sync", "mock-products", DateTimeOffset.UtcNow);

        Assert.Throws<DomainException>(() => job.MarkSucceeded(1, DateTimeOffset.UtcNow));
    }
}
