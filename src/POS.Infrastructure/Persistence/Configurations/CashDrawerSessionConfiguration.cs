using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Entities;
using POS.Infrastructure.Common.Converters;
using POS.Shared.Enums;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class CashDrawerSessionConfiguration : IEntityTypeConfiguration<CashDrawerSession>
{
    public void Configure(EntityTypeBuilder<CashDrawerSession> builder)
    {
        builder.ToTable("cash_drawer_sessions");

        builder.HasKey(s => s.Id);
        builder.Property(s => s.CashierId).HasMaxLength(450).IsRequired();
        builder.Property(s => s.OpeningBalance).HasColumnType("numeric(12,2)").IsRequired();
        builder.Property(s => s.ExpectedClosingBalance).HasColumnType("numeric(12,2)").HasDefaultValue(0m);
        builder.Property(s => s.ActualClosingBalance).HasColumnType("numeric(12,2)");
        builder.Property(s => s.Variance).HasColumnType("numeric(12,2)");
        builder.Property(s => s.Notes).HasMaxLength(500);
        builder.Property(s => s.OpenedAt).HasDefaultValueSql("NOW()");
        builder.HasIndex(s => new { s.CounterId, s.Status });

        builder.Property(s => s.Status)
            .HasConversion(new SnakeCaseEnumConverter<CashDrawerStatus>())
            .HasMaxLength(10)
            .HasDefaultValue(CashDrawerStatus.Open);

        builder.HasOne(s => s.Counter)
            .WithMany()
            .HasForeignKey(s => s.CounterId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.Cashier)
            .WithMany()
            .HasForeignKey(s => s.CashierId)
            .HasPrincipalKey(u => u.Id)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
