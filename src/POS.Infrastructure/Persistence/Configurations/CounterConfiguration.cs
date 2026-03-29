using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Entities;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class CounterConfiguration : IEntityTypeConfiguration<Counter>
{
    public void Configure(EntityTypeBuilder<Counter> builder)
    {
        builder.ToTable("counters");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Name).HasMaxLength(60).IsRequired();
        builder.Property(c => c.LocationLabel).HasMaxLength(120);
        builder.Property(c => c.IsActive).HasDefaultValue(true);
        builder.Property(c => c.IsLocked).HasDefaultValue(false);
        builder.Property(c => c.CreatedAt).HasDefaultValueSql("NOW()");

        builder.HasOne(c => c.LockedBy)
            .WithMany(u => u.LockedCounters)
            .HasForeignKey(c => c.LockedById)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
