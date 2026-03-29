using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Entities;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("products");

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Name).HasMaxLength(255).IsRequired();
        builder.Property(p => p.Brand).HasMaxLength(120);
        builder.Property(p => p.Barcode).HasMaxLength(100);
        builder.Property(p => p.Sku).HasMaxLength(80);
        builder.Property(p => p.WeightUnit).HasMaxLength(20);
        builder.Property(p => p.SellingPrice).HasColumnType("numeric(12,2)").IsRequired();
        builder.Property(p => p.CostPrice).HasColumnType("numeric(12,2)");
        builder.Property(p => p.TaxRate).HasColumnType("numeric(5,2)").HasDefaultValue(0.00m);
        builder.Property(p => p.AiConfidence).HasColumnType("numeric(5,2)");
        builder.Property(p => p.IsActive).HasDefaultValue(true);
        builder.Property(p => p.CreatedAt).HasDefaultValueSql("NOW()");
        builder.Property(p => p.UpdatedAt).HasDefaultValueSql("NOW()");

        builder.HasIndex(p => p.Barcode).IsUnique();
        builder.HasIndex(p => p.Sku).IsUnique();
        builder.HasIndex(p => p.CategoryId);

        builder.HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(p => p.StockLevel)
            .WithOne(sl => sl.Product)
            .HasForeignKey<StockLevel>(sl => sl.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
