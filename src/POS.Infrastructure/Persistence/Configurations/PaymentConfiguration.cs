using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Entities;
using POS.Infrastructure.Common.Converters;
using POS.Shared.Enums;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("payments");

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Amount).HasColumnType("numeric(12,2)").IsRequired();
        builder.Property(p => p.GatewayReference).HasMaxLength(120);
        builder.Property(p => p.CreatedAt).HasDefaultValueSql("NOW()");

        builder.Property(p => p.Method)
            .HasConversion(new SnakeCaseEnumConverter<PaymentMethod>())
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(p => p.Status)
            .HasConversion(new SnakeCaseEnumConverter<PaymentStatus>())
            .HasMaxLength(20)
            .HasDefaultValue(PaymentStatus.Pending);

        builder.HasOne(p => p.Order)
            .WithMany(o => o.Payments)
            .HasForeignKey(p => p.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
