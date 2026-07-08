using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CqrsOrderReadModelApi.Infrastructure.Persistence.Configurations;

public sealed class OrderSummaryReadModelConfiguration : IEntityTypeConfiguration<OrderSummaryReadModel>
{
    public void Configure(EntityTypeBuilder<OrderSummaryReadModel> builder)
    {
        builder.ToTable("order_summaries");

        builder.HasKey(summary => summary.OrderId);

        builder.Property(summary => summary.CustomerName)
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(summary => summary.TotalAmount)
            .HasPrecision(18, 2);

        builder.Property(summary => summary.Currency)
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(summary => summary.PlacedAtUtc)
            .IsRequired();

        builder.Property(summary => summary.LastProjectedVersion)
            .IsRequired();

        builder.Property(summary => summary.LastProjectedAtUtc)
            .IsRequired();
    }
}
