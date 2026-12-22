using Integration.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Integration.Infrastructure.Persistence.Configurations;

public sealed class CanonicalProductConfiguration : IEntityTypeConfiguration<CanonicalProduct>
{
    public void Configure(EntityTypeBuilder<CanonicalProduct> builder)
    {
        builder.ToTable("Products");
        builder.HasKey(product => product.Id);
        builder.Property(product => product.Sku).HasMaxLength(64).IsRequired();
        builder.Property(product => product.Name).HasMaxLength(200).IsRequired();
        builder.Property(product => product.Currency).HasMaxLength(3).IsRequired();
        builder.Property(product => product.SourceSystem).HasMaxLength(100).IsRequired();
        builder.Property(product => product.UnitPrice).HasPrecision(18, 2);
        builder.HasIndex(product => new { product.SourceSystem, product.Sku }).IsUnique();
    }
}
