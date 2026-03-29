using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Entities;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class HeldCartItemConfiguration : IEntityTypeConfiguration<HeldCartItem>
{
    public void Configure(EntityTypeBuilder<HeldCartItem> builder)
    {
        builder.ToTable("held_cart_items");

        builder.HasKey(i => i.Id);
        builder.Property(i => i.UnitPrice).HasColumnType("numeric(12,2)").IsRequired();
        builder.ToTable(t => t.HasCheckConstraint("ck_held_cart_items_qty", "quantity > 0"));

        builder.HasOne(i => i.Cart)
            .WithMany(c => c.Items)
            .HasForeignKey(i => i.CartId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(i => i.Product)
            .WithMany(p => p.HeldCartItems)
            .HasForeignKey(i => i.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
