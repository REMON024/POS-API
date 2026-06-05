using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Entities;
using POS.Infrastructure.Common.Converters;
using POS.Shared.Enums;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class SupplierInvoiceConfiguration : IEntityTypeConfiguration<SupplierInvoice>
{
    public void Configure(EntityTypeBuilder<SupplierInvoice> builder)
    {
        builder.ToTable("supplier_invoices");

        builder.HasKey(i => i.Id);
        builder.Property(i => i.InvoiceNumber).HasMaxLength(50).IsRequired();
        builder.HasIndex(i => i.InvoiceNumber).IsUnique();
        builder.Property(i => i.SupplierName).HasMaxLength(200).IsRequired();
        builder.Property(i => i.Amount).HasColumnType("numeric(12,2)").IsRequired();
        builder.Property(i => i.PaidAmount).HasColumnType("numeric(12,2)").HasDefaultValue(0m);
        builder.Property(i => i.Notes).HasMaxLength(500);
        builder.Property(i => i.CreatedAt).HasDefaultValueSql("NOW()");
        builder.HasIndex(i => new { i.Status, i.DueDate });

        builder.Property(i => i.Status)
            .HasConversion(new SnakeCaseEnumConverter<SupplierInvoiceStatus>())
            .HasMaxLength(20)
            .HasDefaultValue(SupplierInvoiceStatus.Unpaid);

        builder.HasOne(i => i.PurchaseOrder)
            .WithMany()
            .HasForeignKey(i => i.PurchaseOrderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(i => i.JournalEntry)
            .WithMany()
            .HasForeignKey(i => i.JournalEntryId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
