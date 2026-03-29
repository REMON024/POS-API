using POS.Shared.Enums;

namespace POS.Domain.Entities;

public class StockMovement
{
    public Guid        Id            { get; set; } = Guid.NewGuid();
    public Guid        ProductId     { get; set; }
    public string?     UserId        { get; set; }
    public Guid?       ReferenceId   { get; set; }
    public MovementRef? ReferenceType{ get; set; }
    public int         QuantityDelta { get; set; }
    public int         QuantityAfter { get; set; }
    public string?     ReasonCode    { get; set; }
    public string?     Notes         { get; set; }
    public DateTime    CreatedAt     { get; set; } = DateTime.UtcNow;

    // Navigation
    public Product         Product { get; set; } = null!;
    public ApplicationUser? User   { get; set; }
}
