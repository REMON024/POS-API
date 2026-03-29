using POS.Shared.Enums;

namespace POS.Domain.Entities;

public class Order
{
    public Guid        Id                    { get; set; } = Guid.NewGuid();
    public string      OrderNumber           { get; set; } = string.Empty;
    public Guid        CounterId             { get; set; }
    public string      CashierId             { get; set; } = string.Empty;
    public Guid?       CouponId              { get; set; }
    public Guid?       LoyaltyAccountId      { get; set; }
    public decimal     Subtotal              { get; set; }
    public decimal     DiscountTotal         { get; set; } = 0;
    public decimal     TaxTotal              { get; set; } = 0;
    public decimal     Total                 { get; set; }
    public int         LoyaltyPointsEarned   { get; set; } = 0;
    public int         LoyaltyPointsRedeemed { get; set; } = 0;
    public OrderStatus Status                { get; set; } = OrderStatus.Completed;
    public string?     ReceiptUrl            { get; set; }
    public DateTime    CreatedAt             { get; set; } = DateTime.UtcNow;

    // Navigation
    public Counter                       Counter        { get; set; } = null!;
    public ApplicationUser               Cashier        { get; set; } = null!;
    public Coupon?                       Coupon         { get; set; }
    public LoyaltyAccount?               LoyaltyAccount { get; set; }
    public ICollection<OrderItem>        Items          { get; set; } = [];
    public ICollection<Payment>          Payments       { get; set; } = [];
    public ICollection<OrderReturn>      Returns        { get; set; } = [];
    public ICollection<LoyaltyTransaction> LoyaltyTransactions { get; set; } = [];
}
