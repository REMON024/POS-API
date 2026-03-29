using Microsoft.AspNetCore.Identity;
using POS.Shared.Enums;

namespace POS.Domain.Entities;

public class ApplicationUser : IdentityUser
{
    public string FirstName      { get; set; } = string.Empty;
    public string LastName       { get; set; } = string.Empty;
    public string? PinHash       { get; set; }                  // counter PIN login
    public UserRole Role         { get; set; } = UserRole.Cashier;
    public bool IsActive         { get; set; } = true;
    public bool MfaEnabled       { get; set; } = false;
    public string? MfaSecret     { get; set; }
    public short FailedAttempts  { get; set; } = 0;
    public DateTime? LockedUntil { get; set; }
    public DateTime? LastLoginAt { get; set; }
    public DateTime CreatedAt    { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt    { get; set; } = DateTime.UtcNow;

    // Navigation
    public ICollection<Session>       Sessions       { get; set; } = [];
    public ICollection<Counter>       LockedCounters { get; set; } = [];
    public ICollection<Order>         Orders         { get; set; } = [];
    public ICollection<HeldCart>      HeldCarts      { get; set; } = [];
    public ICollection<StockMovement> StockMovements { get; set; } = [];
    public ICollection<OrderReturn>   Returns        { get; set; } = [];
    public ICollection<PurchaseOrder> PurchaseOrders { get; set; } = [];
    public ICollection<Product>       CreatedProducts{ get; set; } = [];
    public ICollection<Promotion>     Promotions     { get; set; } = [];
}
