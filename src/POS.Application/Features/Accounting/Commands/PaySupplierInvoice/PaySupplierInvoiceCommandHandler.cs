using MediatR;
using Microsoft.EntityFrameworkCore;
using POS.Application.Common;
using POS.Application.DTOs.Accounting;
using POS.Domain.Interfaces;
using POS.Infrastructure.Persistence;
using POS.Shared.Enums;

namespace POS.Application.Features.Accounting.Commands.PaySupplierInvoice;

public sealed class PaySupplierInvoiceCommandHandler(
    AppDbContext db,
    IUnitOfWork unitOfWork) : IRequestHandler<PaySupplierInvoiceCommand, Result<SupplierInvoiceDto>>
{
    public async Task<Result<SupplierInvoiceDto>> Handle(
        PaySupplierInvoiceCommand request,
        CancellationToken cancellationToken)
    {
        var invoice = await db.SupplierInvoices
            .FirstOrDefaultAsync(i => i.Id == request.InvoiceId, cancellationToken);

        if (invoice is null)
            return Result<SupplierInvoiceDto>.Failure("Invoice not found.");

        if (invoice.Status == SupplierInvoiceStatus.Paid)
            return Result<SupplierInvoiceDto>.Failure("Invoice is already fully paid.");

        if (invoice.Status == SupplierInvoiceStatus.Cancelled)
            return Result<SupplierInvoiceDto>.Failure("Cannot pay a cancelled invoice.");

        var outstanding = invoice.Amount - invoice.PaidAmount;
        if (request.PaymentAmount > outstanding)
            return Result<SupplierInvoiceDto>.Failure(
                $"Payment amount {request.PaymentAmount:F2} exceeds outstanding balance {outstanding:F2}.");

        invoice.PaidAmount += request.PaymentAmount;
        invoice.Status = invoice.PaidAmount >= invoice.Amount
            ? SupplierInvoiceStatus.Paid
            : SupplierInvoiceStatus.PartiallyPaid;

        await unitOfWork.CommitAsync(cancellationToken);

        return Result<SupplierInvoiceDto>.Success(new SupplierInvoiceDto(
            invoice.Id, invoice.PurchaseOrderId, invoice.InvoiceNumber, invoice.SupplierName,
            invoice.InvoiceDate, invoice.DueDate, invoice.Amount, invoice.PaidAmount,
            invoice.Amount - invoice.PaidAmount, invoice.Status, invoice.Notes, invoice.CreatedAt));
    }
}
