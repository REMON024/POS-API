using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Entities;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class JournalEntryLineConfiguration : IEntityTypeConfiguration<JournalEntryLine>
{
    public void Configure(EntityTypeBuilder<JournalEntryLine> builder)
    {
        builder.ToTable("journal_entry_lines");

        builder.HasKey(l => l.Id);
        builder.Property(l => l.Debit).HasColumnType("numeric(14,2)").HasDefaultValue(0m);
        builder.Property(l => l.Credit).HasColumnType("numeric(14,2)").HasDefaultValue(0m);
        builder.Property(l => l.Description).HasMaxLength(300);
        builder.HasIndex(l => l.JournalEntryId);
        builder.HasIndex(l => l.AccountId);

        builder.HasOne(l => l.JournalEntry)
            .WithMany(e => e.Lines)
            .HasForeignKey(l => l.JournalEntryId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(l => l.Account)
            .WithMany(a => a.Lines)
            .HasForeignKey(l => l.AccountId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
