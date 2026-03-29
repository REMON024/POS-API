namespace POS.Domain.Entities;

public class Product
{
    public Guid      Id           { get; set; } = Guid.NewGuid();
    public string    Name         { get; set; } = string.Empty;
    public string?   Brand        { get; set; }
    public string?   Barcode      { get; set; }
    public string?   Sku          { get; set; }
    public Guid?     CategoryId   { get; set; }
    public decimal   SellingPrice { get; set; }
    public decimal?  CostPrice    { get; set; }
    public decimal   TaxRate      { get; set; } = 0.00m;
    public string?   WeightUnit   { get; set; }
    public decimal?  AiConfidence { get; set; }
    public string?   Description  { get; set; }
    public bool      IsActive     { get; set; } = true;
    public string?   CreatedById  { get; set; }
    public DateTime  CreatedAt    { get; set; } = DateTime.UtcNow;
    public DateTime  UpdatedAt    { get; set; } = DateTime.UtcNow;

    // Navigation
    public Category?                  Category       { get; set; }
    public ApplicationUser?           CreatedBy      { get; set; }
    public StockLevel?                StockLevel     { get; set; }
    public ICollection<ProductImage>  Images         { get; set; } = [];
    public ICollection<StockMovement> StockMovements { get; set; } = [];
    public ICollection<OrderItem>     OrderItems     { get; set; } = [];
    public ICollection<HeldCartItem>  HeldCartItems  { get; set; } = [];
    public ICollection<PurchaseOrder> PurchaseOrders { get; set; } = [];
    public ICollection<Promotion>     Promotions     { get; set; } = [];
}
