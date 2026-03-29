namespace POS.Domain.Entities;

public class Menu
{
    public Guid    Id        { get; set; } = Guid.NewGuid();
    public string  Name      { get; set; } = string.Empty;   // display: "Products"
    public string  Code      { get; set; } = string.Empty;   // machine key: "PRODUCTS"
    public string? Route     { get; set; }                   // "/products"
    public string? Icon      { get; set; }                   // "pi pi-box"
    public Guid?   ParentId  { get; set; }                   // null = top-level
    public int     SortOrder { get; set; } = 0;
    public bool    IsActive  { get; set; } = true;
    public DateTime CreatedAt{ get; set; } = DateTime.UtcNow;

    // Navigation
    public Menu?                            Parent      { get; set; }
    public ICollection<Menu>                Children    { get; set; } = [];
    public ICollection<RoleMenuPermission>  Permissions { get; set; } = [];
}
