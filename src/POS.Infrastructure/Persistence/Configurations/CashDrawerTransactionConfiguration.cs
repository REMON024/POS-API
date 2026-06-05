using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Entities;
using POS.Infrastructure.Common.Converters;
using POS.Shared.Enums;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class CashDrawerTransactionConfiguration : IEntityTypeConfiguration<CashDrawerTransaction>
{
    public void Configure(EntityTypeBuilder<CashDrawerTransaction> builder)
    {
        builder.ToTable("cash_drawer_transactions");

        builder.HasKey(t => t.Id);
        builder.Property(t => t.Amount).HasColumnType("numeric(12,2)").IsRequired();
        builder.Property(t => t.Description).HasMaxLength(300);
        builder.Property(t => t.CreatedAt).HasDefaultValueSql("NOW()");
        builder.HasIndex(t => t.SessionId);

        builder.Property(t => t.Type)
            .HasConversion(new SnakeCaseEnumConverter<CashDrawerTxType>())
            .HasMaxLength(20)
            .IsRequired();

        builder.HasOne(t => t.Session)
            .WithMany(s => s.Transactions)
            .HasForeignKey(t => t.SessionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(t => t.Order)
            .WithMany()
            .HasForeignKey(t => t.OrderId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
