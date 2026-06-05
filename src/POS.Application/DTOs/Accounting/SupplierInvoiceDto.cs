using POS.Shared.Enums;

namespace POS.Application.DTOs.Accounting;

public record SupplierInvoiceDto(
    Guid                  Id,
    Guid                  PurchaseOrderId,
    string                InvoiceNumber,
    string                SupplierName,
    DateTime              InvoiceDate,
    DateTime              DueDate,
    decimal               Amount,
    decimal               PaidAmount,
    decimal               Outstanding,
    SupplierInvoiceStatus Status,
    string?               Notes,
    DateTime              CreatedAt);
