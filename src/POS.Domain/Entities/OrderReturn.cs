using POS.Shared.Enums;

namespace POS.Domain.Entities;

public class OrderReturn
{
    public Guid         Id              { get; set; } = Guid.NewGuid();
    public Guid         OriginalOrderId { get; set; }
    public string       CashierId       { get; set; } = string.Empty;
    public string?      SupervisorId    { get; set; }
    public string       ReasonCode      { get; set; } = string.Empty;
    public string?      Notes           { get; set; }
    public decimal      RefundTotal     { get; set; }
    public RefundMethod RefundMethod    { get; set; }
    public ReturnStatus Status          { get; set; } = ReturnStatus.PendingApproval;
    public DateTime?    ProcessedAt     { get; set; }
    public DateTime     CreatedAt       { get; set; } = DateTime.UtcNow;

    // Navigation
    public Order                     OriginalOrder { get; set; } = null!;
    public ApplicationUser           Cashier       { get; set; } = null!;
    public ApplicationUser?          Supervisor    { get; set; }
    public ICollection<ReturnItem>   Items         { get; set; } = [];
}
