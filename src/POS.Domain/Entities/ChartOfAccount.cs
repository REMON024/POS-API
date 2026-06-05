using POS.Shared.Enums;

namespace POS.Domain.Entities;

public class ChartOfAccount
{
    public Guid           Id             { get; set; } = Guid.NewGuid();
    public string         AccountCode    { get; set; } = string.Empty;
    public string         AccountName    { get; set; } = string.Empty;
    public AccountType    AccountType    { get; set; }
    public AccountSubType AccountSubType { get; set; }
    public Guid?          ParentId       { get; set; }
    public string?        Description    { get; set; }
    public bool           IsActive       { get; set; } = true;
    public bool           IsSystemAccount { get; set; } = false;
    public DateTime       CreatedAt      { get; set; } = DateTime.UtcNow;

    // Navigation
    public ChartOfAccount?              Parent   { get; set; }
    public ICollection<ChartOfAccount>  Children { get; set; } = [];
    public ICollection<JournalEntryLine> Lines   { get; set; } = [];
}
