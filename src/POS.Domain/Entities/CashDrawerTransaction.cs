using POS.Shared.Enums;

namespace POS.Domain.Entities;

public class CashDrawerTransaction
{
    public Guid              Id          { get; set; } = Guid.NewGuid();
    public Guid              SessionId   { get; set; }
    public CashDrawerTxType  Type        { get; set; }
    public decimal           Amount      { get; set; }
    public string?           Description { get; set; }
    public Guid?             OrderId     { get; set; }
    public DateTime          CreatedAt   { get; set; } = DateTime.UtcNow;

    // Navigation
    public CashDrawerSession Session { get; set; } = null!;
    public Order?            Order   { get; set; }
}
