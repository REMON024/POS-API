using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Entities;
using POS.Infrastructure.Common.Converters;
using POS.Shared.Enums;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class FiscalPeriodConfiguration : IEntityTypeConfiguration<FiscalPeriod>
{
    public void Configure(EntityTypeBuilder<FiscalPeriod> builder)
    {
        builder.ToTable("fiscal_periods");

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Name).HasMaxLength(20).IsRequired();
        builder.HasIndex(p => new { p.Year, p.Month }).IsUnique();
        builder.Property(p => p.CreatedAt).HasDefaultValueSql("NOW()");

        builder.Property(p => p.Status)
            .HasConversion(new SnakeCaseEnumConverter<FiscalPeriodStatus>())
            .HasMaxLength(10)
            .HasDefaultValue(FiscalPeriodStatus.Open);
    }
}
