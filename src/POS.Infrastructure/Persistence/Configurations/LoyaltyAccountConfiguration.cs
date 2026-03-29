using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Entities;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class LoyaltyAccountConfiguration : IEntityTypeConfiguration<LoyaltyAccount>
{
    public void Configure(EntityTypeBuilder<LoyaltyAccount> builder)
    {
        builder.ToTable("loyalty_accounts");

        builder.HasKey(la => la.Id);
        builder.Property(la => la.Phone).HasMaxLength(20).IsRequired();
        builder.HasIndex(la => la.Phone).IsUnique();
        builder.Property(la => la.Name).HasMaxLength(120);
        builder.Property(la => la.Email).HasMaxLength(180);
        builder.Property(la => la.PointsBalance).HasDefaultValue(0);
        builder.Property(la => la.CreatedAt).HasDefaultValueSql("NOW()");
        builder.Property(la => la.UpdatedAt).HasDefaultValueSql("NOW()");

        builder.ToTable(t => t.HasCheckConstraint("ck_loyalty_points", "points_balance >= 0"));
    }
}
