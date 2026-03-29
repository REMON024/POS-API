namespace POS.Domain.Entities;

public class HeldCart
{
    public Guid     Id         { get; set; } = Guid.NewGuid();
    public Guid     CounterId  { get; set; }
    public string   CashierId  { get; set; } = string.Empty;
    public string?  Label      { get; set; }
    public DateTime CreatedAt  { get; set; } = DateTime.UtcNow;

    // Navigation
    public Counter                    Counter  { get; set; } = null!;
    public ApplicationUser            Cashier  { get; set; } = null!;
    public ICollection<HeldCartItem>  Items    { get; set; } = [];
}
