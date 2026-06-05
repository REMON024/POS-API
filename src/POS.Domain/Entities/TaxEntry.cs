namespace POS.Domain.Entities;

public class TaxEntry
{
    public Guid     Id             { get; set; } = Guid.NewGuid();
    public Guid     OrderId        { get; set; }
    public Guid     FiscalPeriodId { get; set; }
    public string   TaxType        { get; set; } = "VAT";
    public decimal  Rate           { get; set; }
    public decimal  TaxableAmount  { get; set; }
    public decimal  TaxAmount      { get; set; }
    public DateTime CreatedAt      { get; set; } = DateTime.UtcNow;

    // Navigation
    public Order        Order        { get; set; } = null!;
    public FiscalPeriod FiscalPeriod { get; set; } = null!;
}
