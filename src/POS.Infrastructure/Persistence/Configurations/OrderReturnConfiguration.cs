using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Entities;
using POS.Infrastructure.Common.Converters;
using POS.Shared.Enums;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class OrderReturnConfiguration : IEntityTypeConfiguration<OrderReturn>
{
    public void Configure(EntityTypeBuilder<OrderReturn> builder)
    {
        builder.ToTable("returns");

        builder.HasKey(r => r.Id);
        builder.Property(r => r.ReasonCode).HasMaxLength(80).IsRequired();
        builder.Property(r => r.RefundTotal).HasColumnType("numeric(12,2)").IsRequired();
        builder.Property(r => r.CreatedAt).HasDefaultValueSql("NOW()");

        builder.Property(r => r.RefundMethod)
            .HasConversion(new SnakeCaseEnumConverter<RefundMethod>())
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(r => r.Status)
            .HasConversion(new SnakeCaseEnumConverter<ReturnStatus>())
            .HasMaxLength(30)
            .HasDefaultValue(ReturnStatus.PendingApproval);

        builder.HasOne(r => r.OriginalOrder)
            .WithMany(o => o.Returns)
            .HasForeignKey(r => r.OriginalOrderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Supervisor)
            .WithMany()
            .HasForeignKey(r => r.SupervisorId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
