using POS.Shared.Enums;

namespace POS.Domain.Entities;

public class Coupon
{
    public Guid       Id             { get; set; } = Guid.NewGuid();
    public string     Code           { get; set; } = string.Empty;
    public CouponType DiscountType   { get; set; }
    public decimal    Value          { get; set; }
    public decimal    MinOrderAmount { get; set; } = 0;
    public int?       MaxUses        { get; set; }
    public int        UsedCount      { get; set; } = 0;
    public DateTime?  ExpiresAt      { get; set; }
    public bool       IsActive       { get; set; } = true;
    public DateTime   CreatedAt      { get; set; } = DateTime.UtcNow;

    // Navigation
    public ICollection<Order> Orders { get; set; } = [];
}
