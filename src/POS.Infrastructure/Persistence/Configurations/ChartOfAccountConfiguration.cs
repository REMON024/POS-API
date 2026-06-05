using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Entities;
using POS.Infrastructure.Common.Converters;
using POS.Shared.Enums;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class ChartOfAccountConfiguration : IEntityTypeConfiguration<ChartOfAccount>
{
    public void Configure(EntityTypeBuilder<ChartOfAccount> builder)
    {
        builder.ToTable("chart_of_accounts");

        builder.HasKey(a => a.Id);
        builder.Property(a => a.AccountCode).HasMaxLength(10).IsRequired();
        builder.HasIndex(a => a.AccountCode).IsUnique();
        builder.Property(a => a.AccountName).HasMaxLength(100).IsRequired();
        builder.Property(a => a.Description).HasMaxLength(500);
        builder.Property(a => a.IsActive).HasDefaultValue(true);
        builder.Property(a => a.IsSystemAccount).HasDefaultValue(false);
        builder.Property(a => a.CreatedAt).HasDefaultValueSql("NOW()");

        builder.Property(a => a.AccountType)
            .HasConversion(new SnakeCaseEnumConverter<AccountType>())
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(a => a.AccountSubType)
            .HasConversion(new SnakeCaseEnumConverter<AccountSubType>())
            .HasMaxLength(40)
            .IsRequired();

        builder.HasOne(a => a.Parent)
            .WithMany(a => a.Children)
            .HasForeignKey(a => a.ParentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
