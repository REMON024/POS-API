namespace POS.Domain.Entities;

public class ReturnItem
{
    public Guid    Id           { get; set; } = Guid.NewGuid();
    public Guid    ReturnId     { get; set; }
    public Guid    OrderItemId  { get; set; }
    public int     Quantity     { get; set; }
    public decimal RefundAmount { get; set; }

    // Navigation
    public OrderReturn Return    { get; set; } = null!;
    public OrderItem   OrderItem { get; set; } = null!;
}
