using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Entities;
using POS.Infrastructure.Common.Converters;
using POS.Shared.Enums;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class RoleMenuPermissionConfiguration : IEntityTypeConfiguration<RoleMenuPermission>
{
    public void Configure(EntityTypeBuilder<RoleMenuPermission> builder)
    {
        builder.ToTable("role_menu_permissions");

        builder.HasKey(rmp => rmp.Id);

        // Each role can have only one permission row per menu
        builder.HasIndex(rmp => new { rmp.Role, rmp.MenuId }).IsUnique();

        builder.Property(rmp => rmp.Role)
            .HasConversion(new SnakeCaseEnumConverter<UserRole>())
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(rmp => rmp.CanView).HasDefaultValue(false);
        builder.Property(rmp => rmp.CanCreate).HasDefaultValue(false);
        builder.Property(rmp => rmp.CanEdit).HasDefaultValue(false);
        builder.Property(rmp => rmp.CanDelete).HasDefaultValue(false);
        builder.Property(rmp => rmp.CreatedAt).HasDefaultValueSql("NOW()");
        builder.Property(rmp => rmp.UpdatedAt).HasDefaultValueSql("NOW()");

        builder.HasOne(rmp => rmp.Menu)
            .WithMany(m => m.Permissions)
            .HasForeignKey(rmp => rmp.MenuId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
