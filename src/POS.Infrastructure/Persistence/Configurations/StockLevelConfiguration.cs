using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Entities;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class StockLevelConfiguration : IEntityTypeConfiguration<StockLevel>
{
    public void Configure(EntityTypeBuilder<StockLevel> builder)
    {
        builder.ToTable("stock_levels");

        builder.HasKey(sl => sl.Id);
        builder.HasIndex(sl => sl.ProductId).IsUnique();
        builder.Property(sl => sl.Quantity).HasDefaultValue(0);
        builder.Property(sl => sl.ReorderThreshold).HasDefaultValue(10);
        builder.Property(sl => sl.UpdatedAt).HasDefaultValueSql("NOW()");

        builder.ToTable(t => t.HasCheckConstraint("ck_stock_levels_quantity", "quantity >= 0"));
    }
}
