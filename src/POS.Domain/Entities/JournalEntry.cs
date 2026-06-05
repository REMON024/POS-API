using POS.Shared.Enums;

namespace POS.Domain.Entities;

public class JournalEntry
{
    public Guid               Id            { get; set; } = Guid.NewGuid();
    public string             EntryNumber   { get; set; } = string.Empty;
    public Guid               FiscalPeriodId { get; set; }
    public string             Description   { get; set; } = string.Empty;
    public string?            Reference     { get; set; }
    public Guid?              ReferenceId   { get; set; }
    public JournalEntryStatus Status        { get; set; } = JournalEntryStatus.Draft;
    public Guid?              ReversalOfId  { get; set; }
    public string             CreatedBy     { get; set; } = string.Empty;
    public DateTime?          PostedAt      { get; set; }
    public DateTime           CreatedAt     { get; set; } = DateTime.UtcNow;

    // Navigation
    public FiscalPeriod              FiscalPeriod  { get; set; } = null!;
    public JournalEntry?             ReversalOf    { get; set; }
    public JournalEntry?             Reversal      { get; set; }
    public ICollection<JournalEntryLine> Lines     { get; set; } = [];
}
