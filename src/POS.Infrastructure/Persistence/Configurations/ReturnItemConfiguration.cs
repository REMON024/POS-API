using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Entities;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class ReturnItemConfiguration : IEntityTypeConfiguration<ReturnItem>
{
    public void Configure(EntityTypeBuilder<ReturnItem> builder)
    {
        builder.ToTable("return_items");

        builder.HasKey(ri => ri.Id);
        builder.Property(ri => ri.RefundAmount).HasColumnType("numeric(12,2)").IsRequired();
        builder.ToTable(t => t.HasCheckConstraint("ck_return_items_qty", "quantity > 0"));

        builder.HasOne(ri => ri.Return)
            .WithMany(r => r.Items)
            .HasForeignKey(ri => ri.ReturnId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(ri => ri.OrderItem)
            .WithMany(oi => oi.ReturnItems)
            .HasForeignKey(ri => ri.OrderItemId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
