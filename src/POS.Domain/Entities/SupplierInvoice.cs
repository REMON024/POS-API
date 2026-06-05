using POS.Shared.Enums;

namespace POS.Domain.Entities;

public class SupplierInvoice
{
    public Guid                  Id              { get; set; } = Guid.NewGuid();
    public Guid                  PurchaseOrderId { get; set; }
    public string                InvoiceNumber   { get; set; } = string.Empty;
    public string                SupplierName    { get; set; } = string.Empty;
    public DateTime              InvoiceDate     { get; set; }
    public DateTime              DueDate         { get; set; }
    public decimal               Amount          { get; set; }
    public decimal               PaidAmount      { get; set; } = 0;
    public SupplierInvoiceStatus Status          { get; set; } = SupplierInvoiceStatus.Unpaid;
    public Guid?                 JournalEntryId  { get; set; }
    public string?               Notes           { get; set; }
    public DateTime              CreatedAt       { get; set; } = DateTime.UtcNow;

    // Navigation
    public PurchaseOrder  PurchaseOrder { get; set; } = null!;
    public JournalEntry?  JournalEntry  { get; set; }
}
