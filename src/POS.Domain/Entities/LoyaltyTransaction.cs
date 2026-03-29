using POS.Shared.Enums;

namespace POS.Domain.Entities;

public class LoyaltyTransaction
{
    public Guid           Id           { get; set; } = Guid.NewGuid();
    public Guid           AccountId    { get; set; }
    public Guid?          OrderId      { get; set; }
    public LoyaltyTxType  Type         { get; set; }
    public int            PointsDelta  { get; set; }
    public int            BalanceAfter { get; set; }
    public string?        Note         { get; set; }
    public DateTime       CreatedAt    { get; set; } = DateTime.UtcNow;

    // Navigation
    public LoyaltyAccount Account { get; set; } = null!;
    public Order?          Order  { get; set; }
}
