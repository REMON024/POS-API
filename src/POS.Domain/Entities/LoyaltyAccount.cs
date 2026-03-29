namespace POS.Domain.Entities;

public class LoyaltyAccount
{
    public Guid     Id             { get; set; } = Guid.NewGuid();
    public string   Phone          { get; set; } = string.Empty;
    public string?  Name           { get; set; }
    public string?  Email          { get; set; }
    public int      PointsBalance  { get; set; } = 0;
    public DateTime CreatedAt      { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt      { get; set; } = DateTime.UtcNow;

    // Navigation
    public ICollection<LoyaltyTransaction> Transactions { get; set; } = [];
    public ICollection<Order>              Orders       { get; set; } = [];
}
