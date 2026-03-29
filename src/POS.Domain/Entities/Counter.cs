namespace POS.Domain.Entities;

public class Counter
{
    public Guid     Id            { get; set; } = Guid.NewGuid();
    public string   Name          { get; set; } = string.Empty;
    public string?  LocationLabel { get; set; }
    public bool     IsActive      { get; set; } = true;
    public bool     IsLocked      { get; set; } = false;
    public string?  LockedById    { get; set; }
    public DateTime? LastActiveAt { get; set; }
    public DateTime CreatedAt     { get; set; } = DateTime.UtcNow;

    // Navigation
    public ApplicationUser?       LockedBy   { get; set; }
    public ICollection<Session>   Sessions   { get; set; } = [];
    public ICollection<Order>     Orders     { get; set; } = [];
    public ICollection<HeldCart>  HeldCarts  { get; set; } = [];
}
