using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Entities;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.ToTable("order_items");

        builder.HasKey(i => i.Id);
        builder.Property(i => i.UnitPrice).HasColumnType("numeric(12,2)").IsRequired();
        builder.Property(i => i.DiscountAmount).HasColumnType("numeric(12,2)").HasDefaultValue(0m);
        builder.Property(i => i.TaxAmount).HasColumnType("numeric(12,2)").HasDefaultValue(0m);
        builder.Property(i => i.LineTotal).HasColumnType("numeric(12,2)").IsRequired();
        builder.ToTable(t => t.HasCheckConstraint("ck_order_items_qty", "quantity > 0"));

        builder.HasIndex(i => i.OrderId);
        builder.HasIndex(i => i.ProductId);

        builder.HasOne(i => i.Order)
            .WithMany(o => o.Items)
            .HasForeignKey(i => i.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(i => i.Product)
            .WithMany(p => p.OrderItems)
            .HasForeignKey(i => i.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(i => i.Promotion)
            .WithMany(p => p.OrderItems)
            .HasForeignKey(i => i.PromotionId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
