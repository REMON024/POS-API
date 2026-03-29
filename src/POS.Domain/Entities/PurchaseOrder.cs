using POS.Shared.Enums;

namespace POS.Domain.Entities;

public class PurchaseOrder
{
    public Guid     Id              { get; set; } = Guid.NewGuid();
    public Guid     ProductId       { get; set; }
    public string   ManagerId       { get; set; } = string.Empty;
    public int      QuantityOrdered { get; set; }
    public string?  SupplierNote    { get; set; }
    public PoStatus Status          { get; set; } = PoStatus.Draft;
    public DateTime? SentAt         { get; set; }
    public DateTime? ReceivedAt     { get; set; }
    public DateTime CreatedAt       { get; set; } = DateTime.UtcNow;

    // Navigation
    public Product         Product { get; set; } = null!;
    public ApplicationUser Manager { get; set; } = null!;
}
