using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Entities;
using POS.Infrastructure.Common.Converters;
using POS.Shared.Enums;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class PurchaseOrderConfiguration : IEntityTypeConfiguration<PurchaseOrder>
{
    public void Configure(EntityTypeBuilder<PurchaseOrder> builder)
    {
        builder.ToTable("purchase_orders");

        builder.HasKey(po => po.Id);
        builder.Property(po => po.CreatedAt).HasDefaultValueSql("NOW()");
        builder.ToTable(t => t.HasCheckConstraint("ck_po_qty", "quantity_ordered > 0"));

        builder.Property(po => po.Status)
            .HasConversion(new SnakeCaseEnumConverter<PoStatus>())
            .HasMaxLength(30)
            .HasDefaultValue(PoStatus.Draft);

        builder.HasOne(po => po.Product)
            .WithMany(p => p.PurchaseOrders)
            .HasForeignKey(po => po.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
