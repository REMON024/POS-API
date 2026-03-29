using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Entities;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class HeldCartConfiguration : IEntityTypeConfiguration<HeldCart>
{
    public void Configure(EntityTypeBuilder<HeldCart> builder)
    {
        builder.ToTable("held_carts");

        builder.HasKey(h => h.Id);
        builder.Property(h => h.Label).HasMaxLength(80);
        builder.Property(h => h.CreatedAt).HasDefaultValueSql("NOW()");

        builder.HasOne(h => h.Counter)
            .WithMany(c => c.HeldCarts)
            .HasForeignKey(h => h.CounterId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
