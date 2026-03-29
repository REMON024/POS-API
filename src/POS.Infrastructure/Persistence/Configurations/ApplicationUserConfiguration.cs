using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Entities;
using POS.Infrastructure.Common.Converters;
using POS.Shared.Enums;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.ToTable("users");

        builder.Property(u => u.FirstName).HasMaxLength(120).IsRequired();
        builder.Property(u => u.LastName).HasMaxLength(120).IsRequired();
        builder.Property(u => u.PinHash).HasColumnType("text");
        builder.Property(u => u.MfaSecret).HasColumnType("text");
        builder.Property(u => u.IsActive).HasDefaultValue(true);
        builder.Property(u => u.MfaEnabled).HasDefaultValue(false);
        builder.Property(u => u.FailedAttempts).HasDefaultValue((short)0);
        builder.Property(u => u.CreatedAt).HasDefaultValueSql("NOW()");
        builder.Property(u => u.UpdatedAt).HasDefaultValueSql("NOW()");

        builder.Property(u => u.Role)
            .HasConversion(new SnakeCaseEnumConverter<UserRole>())
            .HasMaxLength(30)
            .IsRequired();

        // Relationships
        builder.HasMany(u => u.Sessions)
            .WithOne(s => s.User)
            .HasForeignKey(s => s.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(u => u.Orders)
            .WithOne(o => o.Cashier)
            .HasForeignKey(o => o.CashierId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(u => u.HeldCarts)
            .WithOne(h => h.Cashier)
            .HasForeignKey(h => h.CashierId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(u => u.StockMovements)
            .WithOne(sm => sm.User)
            .HasForeignKey(sm => sm.UserId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(u => u.CreatedProducts)
            .WithOne(p => p.CreatedBy)
            .HasForeignKey(p => p.CreatedById)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(u => u.Promotions)
            .WithOne(p => p.CreatedBy)
            .HasForeignKey(p => p.CreatedById)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(u => u.PurchaseOrders)
            .WithOne(po => po.Manager)
            .HasForeignKey(po => po.ManagerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
