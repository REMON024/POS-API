using POS.Shared.Enums;

namespace POS.Domain.Entities;

public class FiscalPeriod
{
    public Guid               Id         { get; set; } = Guid.NewGuid();
    public int                Year       { get; set; }
    public int                Month      { get; set; }
    public string             Name       { get; set; } = string.Empty;
    public DateTime           StartDate  { get; set; }
    public DateTime           EndDate    { get; set; }
    public FiscalPeriodStatus Status     { get; set; } = FiscalPeriodStatus.Open;
    public DateTime?          ClosedAt   { get; set; }
    public string?            ClosedBy   { get; set; }
    public DateTime           CreatedAt  { get; set; } = DateTime.UtcNow;

    // Navigation
    public ICollection<JournalEntry> JournalEntries { get; set; } = [];
    public ICollection<Expense>      Expenses       { get; set; } = [];
    public ICollection<TaxEntry>     TaxEntries     { get; set; } = [];
}
