using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Entities;
using POS.Infrastructure.Common.Converters;
using POS.Shared.Enums;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class StockMovementConfiguration : IEntityTypeConfiguration<StockMovement>
{
    public void Configure(EntityTypeBuilder<StockMovement> builder)
    {
        builder.ToTable("stock_movements");

        builder.HasKey(sm => sm.Id);
        builder.Property(sm => sm.ReasonCode).HasMaxLength(80);
        builder.Property(sm => sm.CreatedAt).HasDefaultValueSql("NOW()");

        builder.Property(sm => sm.ReferenceType)
            .HasConversion(new SnakeCaseEnumConverter<MovementRef>())
            .HasMaxLength(30);

        builder.HasIndex(sm => new { sm.ProductId, sm.CreatedAt });

        builder.HasOne(sm => sm.Product)
            .WithMany(p => p.StockMovements)
            .HasForeignKey(sm => sm.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
