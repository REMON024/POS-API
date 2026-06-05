namespace POS.Domain.Entities;

public class JournalEntryLine
{
    public Guid     Id             { get; set; } = Guid.NewGuid();
    public Guid     JournalEntryId { get; set; }
    public Guid     AccountId      { get; set; }
    public string?  Description    { get; set; }
    public decimal  Debit          { get; set; } = 0;
    public decimal  Credit         { get; set; } = 0;
    public int      LineOrder      { get; set; }

    // Navigation
    public JournalEntry   JournalEntry { get; set; } = null!;
    public ChartOfAccount Account      { get; set; } = null!;
}
