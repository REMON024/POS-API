using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Entities;
using POS.Infrastructure.Common.Converters;
using POS.Shared.Enums;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class CouponConfiguration : IEntityTypeConfiguration<Coupon>
{
    public void Configure(EntityTypeBuilder<Coupon> builder)
    {
        builder.ToTable("coupons");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Code).HasMaxLength(40).IsRequired();
        builder.HasIndex(c => c.Code).IsUnique();
        builder.Property(c => c.Value).HasColumnType("numeric(12,2)").IsRequired();
        builder.Property(c => c.MinOrderAmount).HasColumnType("numeric(12,2)").HasDefaultValue(0m);
        builder.Property(c => c.UsedCount).HasDefaultValue(0);
        builder.Property(c => c.IsActive).HasDefaultValue(true);
        builder.Property(c => c.CreatedAt).HasDefaultValueSql("NOW()");

        builder.Property(c => c.DiscountType)
            .HasConversion(new SnakeCaseEnumConverter<CouponType>())
            .HasMaxLength(30)
            .IsRequired();
    }
}
