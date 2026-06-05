using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Entities;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class TaxEntryConfiguration : IEntityTypeConfiguration<TaxEntry>
{
    public void Configure(EntityTypeBuilder<TaxEntry> builder)
    {
        builder.ToTable("tax_entries");

        builder.HasKey(t => t.Id);
        builder.Property(t => t.TaxType).HasMaxLength(10).IsRequired();
        builder.Property(t => t.Rate).HasColumnType("numeric(6,4)").IsRequired();
        builder.Property(t => t.TaxableAmount).HasColumnType("numeric(12,2)").IsRequired();
        builder.Property(t => t.TaxAmount).HasColumnType("numeric(12,2)").IsRequired();
        builder.Property(t => t.CreatedAt).HasDefaultValueSql("NOW()");
        builder.HasIndex(t => new { t.FiscalPeriodId, t.TaxType });

        builder.HasOne(t => t.Order)
            .WithMany()
            .HasForeignKey(t => t.OrderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.FiscalPeriod)
            .WithMany(p => p.TaxEntries)
            .HasForeignKey(t => t.FiscalPeriodId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
