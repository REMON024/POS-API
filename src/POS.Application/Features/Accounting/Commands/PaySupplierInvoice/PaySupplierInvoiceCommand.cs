using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.Accounting;

namespace POS.Application.Features.Accounting.Commands.PaySupplierInvoice;

public sealed record PaySupplierInvoiceCommand(
    Guid    InvoiceId,
    decimal PaymentAmount) : IRequest<Result<SupplierInvoiceDto>>;
