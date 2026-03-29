namespace POS.Domain.Entities;

public class HeldCartItem
{
    public Guid    Id        { get; set; } = Guid.NewGuid();
    public Guid    CartId    { get; set; }
    public Guid    ProductId { get; set; }
    public int     Quantity  { get; set; }
    public decimal UnitPrice { get; set; }

    // Navigation
    public HeldCart Cart    { get; set; } = null!;
    public Product  Product { get; set; } = null!;
}
