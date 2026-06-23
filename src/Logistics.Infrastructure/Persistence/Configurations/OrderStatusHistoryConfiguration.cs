using Logistics.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logistics.Infrastructure.Persistence.Configurations;

public class OrderStatusHistoryConfiguration : IEntityTypeConfiguration<OrderStatusHistory>
{
    public void Configure(EntityTypeBuilder<OrderStatusHistory> builder)
    {
        builder.ToTable("order_status_history");
        builder.HasKey(h => h.Id);
        builder.Property(h => h.Status).IsRequired();
        builder.Property(h => h.Notes).HasMaxLength(500);
        builder.Property(h => h.CreatedAt).IsRequired();
        builder.HasIndex(h => new { h.OrderId, h.CreatedAt });
    }
}
