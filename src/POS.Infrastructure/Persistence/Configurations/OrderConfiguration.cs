using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Entities;
using POS.Infrastructure.Common.Converters;
using POS.Shared.Enums;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("orders");

        builder.HasKey(o => o.Id);
        builder.Property(o => o.OrderNumber).HasMaxLength(20).IsRequired();
        builder.HasIndex(o => o.OrderNumber).IsUnique();
        builder.Property(o => o.Subtotal).HasColumnType("numeric(12,2)").IsRequired();
        builder.Property(o => o.DiscountTotal).HasColumnType("numeric(12,2)").HasDefaultValue(0m);
        builder.Property(o => o.TaxTotal).HasColumnType("numeric(12,2)").HasDefaultValue(0m);
        builder.Property(o => o.Total).HasColumnType("numeric(12,2)").IsRequired();
        builder.Property(o => o.LoyaltyPointsEarned).HasDefaultValue(0);
        builder.Property(o => o.LoyaltyPointsRedeemed).HasDefaultValue(0);
        builder.Property(o => o.CreatedAt).HasDefaultValueSql("NOW()");

        builder.Property(o => o.Status)
            .HasConversion(new SnakeCaseEnumConverter<OrderStatus>())
            .HasMaxLength(20)
            .HasDefaultValue(OrderStatus.Completed);

        builder.HasIndex(o => new { o.CounterId, o.CreatedAt });
        builder.HasIndex(o => new { o.CashierId, o.CreatedAt });
        builder.HasIndex(o => o.CreatedAt);

        builder.HasOne(o => o.Counter)
            .WithMany(c => c.Orders)
            .HasForeignKey(o => o.CounterId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(o => o.Coupon)
            .WithMany(c => c.Orders)
            .HasForeignKey(o => o.CouponId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(o => o.LoyaltyAccount)
            .WithMany(la => la.Orders)
            .HasForeignKey(o => o.LoyaltyAccountId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
