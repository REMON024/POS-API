using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Entities;
using POS.Infrastructure.Common.Converters;
using POS.Shared.Enums;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class JournalEntryConfiguration : IEntityTypeConfiguration<JournalEntry>
{
    public void Configure(EntityTypeBuilder<JournalEntry> builder)
    {
        builder.ToTable("journal_entries");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.EntryNumber).HasMaxLength(20).IsRequired();
        builder.HasIndex(e => e.EntryNumber).IsUnique();
        builder.Property(e => e.Description).HasMaxLength(500).IsRequired();
        builder.Property(e => e.Reference).HasMaxLength(50);
        builder.Property(e => e.CreatedBy).HasMaxLength(450).IsRequired();
        builder.Property(e => e.CreatedAt).HasDefaultValueSql("NOW()");
        builder.HasIndex(e => new { e.FiscalPeriodId, e.Status });
        builder.HasIndex(e => new { e.Reference, e.ReferenceId });

        builder.Property(e => e.Status)
            .HasConversion(new SnakeCaseEnumConverter<JournalEntryStatus>())
            .HasMaxLength(10)
            .HasDefaultValue(JournalEntryStatus.Draft);

        builder.HasOne(e => e.FiscalPeriod)
            .WithMany(p => p.JournalEntries)
            .HasForeignKey(e => e.FiscalPeriodId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.ReversalOf)
            .WithOne(e => e.Reversal)
            .HasForeignKey<JournalEntry>(e => e.ReversalOfId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
