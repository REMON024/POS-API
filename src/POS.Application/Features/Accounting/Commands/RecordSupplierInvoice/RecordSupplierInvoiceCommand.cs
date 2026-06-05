using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.Accounting;

namespace POS.Application.Features.Accounting.Commands.RecordSupplierInvoice;

public sealed record RecordSupplierInvoiceCommand(
    Guid     PurchaseOrderId,
    string   InvoiceNumber,
    string   SupplierName,
    DateTime InvoiceDate,
    DateTime DueDate,
    decimal  Amount,
    string?  Notes) : IRequest<Result<SupplierInvoiceDto>>;
