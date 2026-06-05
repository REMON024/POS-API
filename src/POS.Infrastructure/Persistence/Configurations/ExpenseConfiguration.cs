using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Entities;
using POS.Infrastructure.Common.Converters;
using POS.Shared.Enums;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class ExpenseConfiguration : IEntityTypeConfiguration<Expense>
{
    public void Configure(EntityTypeBuilder<Expense> builder)
    {
        builder.ToTable("expenses");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Description).HasMaxLength(500).IsRequired();
        builder.Property(e => e.Amount).HasColumnType("numeric(12,2)").IsRequired();
        builder.Property(e => e.ReceiptUrl).HasMaxLength(500);
        builder.Property(e => e.CreatedBy).HasMaxLength(450).IsRequired();
        builder.Property(e => e.CreatedAt).HasDefaultValueSql("NOW()");
        builder.HasIndex(e => new { e.FiscalPeriodId, e.Category });

        builder.Property(e => e.Category)
            .HasConversion(new SnakeCaseEnumConverter<ExpenseCategory>())
            .HasMaxLength(30)
            .IsRequired();

        builder.HasOne(e => e.FiscalPeriod)
            .WithMany(p => p.Expenses)
            .HasForeignKey(e => e.FiscalPeriodId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.JournalEntry)
            .WithMany()
            .HasForeignKey(e => e.JournalEntryId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(e => e.CreatedByUser)
            .WithMany()
            .HasForeignKey(e => e.CreatedBy)
            .HasPrincipalKey(u => u.Id)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
