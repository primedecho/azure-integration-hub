using Integration.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Integration.Infrastructure.Persistence.Configurations;

public sealed class IntegrationJobConfiguration : IEntityTypeConfiguration<IntegrationJob>
{
    public void Configure(EntityTypeBuilder<IntegrationJob> builder)
    {
        builder.ToTable("IntegrationJobs");
        builder.HasKey(job => job.Id);
        builder.Property(job => job.JobType).HasMaxLength(100).IsRequired();
        builder.Property(job => job.ConnectorName).HasMaxLength(100).IsRequired();
        builder.Property(job => job.CorrelationId).HasMaxLength(64).IsRequired();
        builder.Property(job => job.Error).HasMaxLength(2000);
        builder.Property(job => job.Status).HasConversion<string>().HasMaxLength(32);
        builder.HasIndex(job => job.Status);
    }
}
