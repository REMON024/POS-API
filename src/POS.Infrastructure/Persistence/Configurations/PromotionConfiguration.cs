using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Entities;
using POS.Infrastructure.Common.Converters;
using POS.Shared.Enums;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class PromotionConfiguration : IEntityTypeConfiguration<Promotion>
{
    public void Configure(EntityTypeBuilder<Promotion> builder)
    {
        builder.ToTable("promotions");

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Name).HasMaxLength(160).IsRequired();
        builder.Property(p => p.Value).HasColumnType("numeric(12,2)").IsRequired();
        builder.Property(p => p.Priority).HasDefaultValue((short)0);
        builder.Property(p => p.IsStackable).HasDefaultValue(false);
        builder.Property(p => p.IsActive).HasDefaultValue(true);
        builder.Property(p => p.CreatedAt).HasDefaultValueSql("NOW()");

        builder.Property(p => p.Type)
            .HasConversion(new SnakeCaseEnumConverter<PromoType>())
            .HasMaxLength(30)
            .IsRequired();

        builder.HasOne(p => p.ScopeProduct)
            .WithMany(pr => pr.Promotions)
            .HasForeignKey(p => p.ScopeProductId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(p => p.ScopeCategory)
            .WithMany()
            .HasForeignKey(p => p.ScopeCategoryId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
