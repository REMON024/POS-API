using POS.Shared.Enums;

namespace POS.Domain.Entities;

public class RoleMenuPermission
{
    public Guid     Id        { get; set; } = Guid.NewGuid();
    public UserRole Role      { get; set; }
    public Guid     MenuId    { get; set; }
    public bool     CanView   { get; set; } = false;
    public bool     CanCreate { get; set; } = false;
    public bool     CanEdit   { get; set; } = false;
    public bool     CanDelete { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Menu Menu { get; set; } = null!;
}
