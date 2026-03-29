namespace POS.Domain.Entities;

public class StockLevel
{
    public Guid     Id                { get; set; } = Guid.NewGuid();
    public Guid     ProductId         { get; set; }
    public int      Quantity          { get; set; } = 0;
    public int      ReorderThreshold  { get; set; } = 10;
    public DateTime UpdatedAt         { get; set; } = DateTime.UtcNow;

    // Navigation
    public Product Product { get; set; } = null!;
}
