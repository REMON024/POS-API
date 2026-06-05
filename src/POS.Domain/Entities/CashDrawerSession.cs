using POS.Shared.Enums;

namespace POS.Domain.Entities;

public class CashDrawerSession
{
    public Guid             Id                     { get; set; } = Guid.NewGuid();
    public Guid             CounterId              { get; set; }
    public string           CashierId              { get; set; } = string.Empty;
    public decimal          OpeningBalance         { get; set; }
    public decimal          ExpectedClosingBalance { get; set; }
    public decimal?         ActualClosingBalance   { get; set; }
    public decimal?         Variance               { get; set; }
    public CashDrawerStatus Status                 { get; set; } = CashDrawerStatus.Open;
    public string?          Notes                  { get; set; }
    public DateTime         OpenedAt               { get; set; } = DateTime.UtcNow;
    public DateTime?        ClosedAt               { get; set; }

    // Navigation
    public Counter                          Counter      { get; set; } = null!;
    public ApplicationUser                  Cashier      { get; set; } = null!;
    public ICollection<CashDrawerTransaction> Transactions { get; set; } = [];
}
