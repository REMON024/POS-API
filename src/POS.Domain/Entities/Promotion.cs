using POS.Shared.Enums;

namespace POS.Domain.Entities;

public class Promotion
{
    public Guid       Id              { get; set; } = Guid.NewGuid();
    public string     Name            { get; set; } = string.Empty;
    public PromoType  Type            { get; set; }
    public decimal    Value           { get; set; }
    public Guid?      ScopeProductId  { get; set; }
    public Guid?      ScopeCategoryId { get; set; }
    public int?       BuyQty          { get; set; }
    public int?       GetQty          { get; set; }
    public short      Priority        { get; set; } = 0;
    public bool       IsStackable     { get; set; } = false;
    public DateTime?  StartsAt        { get; set; }
    public DateTime?  EndsAt          { get; set; }
    public bool       IsActive        { get; set; } = true;
    public string?    CreatedById     { get; set; }
    public DateTime   CreatedAt       { get; set; } = DateTime.UtcNow;

    // Navigation
    public Product?        ScopeProduct  { get; set; }
    public Category?       ScopeCategory { get; set; }
    public ApplicationUser? CreatedBy    { get; set; }
    public ICollection<OrderItem> OrderItems { get; set; } = [];
}
