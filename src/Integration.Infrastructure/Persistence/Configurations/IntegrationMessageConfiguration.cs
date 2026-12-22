using Integration.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Integration.Infrastructure.Persistence.Configurations;

public sealed class IntegrationMessageConfiguration : IEntityTypeConfiguration<IntegrationMessage>
{
    public void Configure(EntityTypeBuilder<IntegrationMessage> builder)
    {
        builder.ToTable("IntegrationMessages");
        builder.HasKey(message => message.Id);
        builder.Property(message => message.MessageType).HasMaxLength(100).IsRequired();
        builder.Property(message => message.PayloadJson).IsRequired();
        builder.Property(message => message.CorrelationId).HasMaxLength(64).IsRequired();
        builder.Property(message => message.IdempotencyKey).HasMaxLength(200).IsRequired();
        builder.Property(message => message.Error).HasMaxLength(2000);
        builder.Property(message => message.Status).HasConversion<string>().HasMaxLength(32);
        builder.HasIndex(message => message.IdempotencyKey).IsUnique();
        builder.HasIndex(message => message.Status);
    }
}
