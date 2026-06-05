using POS.Shared.Enums;

namespace POS.Domain.Entities;

public class Expense
{
    public Guid            Id             { get; set; } = Guid.NewGuid();
    public Guid            FiscalPeriodId { get; set; }
    public ExpenseCategory Category       { get; set; }
    public string          Description    { get; set; } = string.Empty;
    public decimal         Amount         { get; set; }
    public string?         ReceiptUrl     { get; set; }
    public string          CreatedBy      { get; set; } = string.Empty;
    public Guid?           JournalEntryId { get; set; }
    public DateTime        PaidAt         { get; set; }
    public DateTime        CreatedAt      { get; set; } = DateTime.UtcNow;

    // Navigation
    public FiscalPeriod   FiscalPeriod  { get; set; } = null!;
    public JournalEntry?  JournalEntry  { get; set; }
    public ApplicationUser CreatedByUser { get; set; } = null!;
}
