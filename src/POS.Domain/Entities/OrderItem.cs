namespace POS.Domain.Entities;

public class OrderItem
{
    public Guid    Id             { get; set; } = Guid.NewGuid();
    public Guid    OrderId        { get; set; }
    public Guid    ProductId      { get; set; }
    public Guid?   PromotionId    { get; set; }
    public int     Quantity       { get; set; }
    public decimal UnitPrice      { get; set; }
    public decimal DiscountAmount { get; set; } = 0;
    public decimal TaxAmount      { get; set; } = 0;
    public decimal LineTotal      { get; set; }

    // Navigation
    public Order      Order     { get; set; } = null!;
    public Product    Product   { get; set; } = null!;
    public Promotion? Promotion { get; set; }
    public ICollection<ReturnItem> ReturnItems { get; set; } = [];
}
