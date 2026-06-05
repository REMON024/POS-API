using MediatR;
using Microsoft.EntityFrameworkCore;
using POS.Application.Common;
using POS.Application.DTOs.Accounting;
using POS.Domain.Entities;
using POS.Domain.Interfaces;
using POS.Infrastructure.Persistence;

namespace POS.Application.Features.Accounting.Commands.RecordSupplierInvoice;

public sealed class RecordSupplierInvoiceCommandHandler(
    AppDbContext db,
    IUnitOfWork unitOfWork) : IRequestHandler<RecordSupplierInvoiceCommand, Result<SupplierInvoiceDto>>
{
    public async Task<Result<SupplierInvoiceDto>> Handle(
        RecordSupplierInvoiceCommand request,
        CancellationToken cancellationToken)
    {
        var poExists = await db.PurchaseOrders
            .AnyAsync(p => p.Id == request.PurchaseOrderId, cancellationToken);

        if (!poExists)
            return Result<SupplierInvoiceDto>.Failure("Purchase order not found.");

        var dupInvoice = await db.SupplierInvoices
            .AnyAsync(i => i.InvoiceNumber == request.InvoiceNumber, cancellationToken);

        if (dupInvoice)
            return Result<SupplierInvoiceDto>.Failure(
                $"Invoice number '{request.InvoiceNumber}' already recorded.");

        var invoice = new SupplierInvoice
        {
            PurchaseOrderId = request.PurchaseOrderId,
            InvoiceNumber   = request.InvoiceNumber,
            SupplierName    = request.SupplierName,
            InvoiceDate     = request.InvoiceDate,
            DueDate         = request.DueDate,
            Amount          = request.Amount,
            Notes           = request.Notes
        };

        await db.SupplierInvoices.AddAsync(invoice, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);

        return Result<SupplierInvoiceDto>.Success(new SupplierInvoiceDto(
            invoice.Id, invoice.PurchaseOrderId, invoice.InvoiceNumber, invoice.SupplierName,
            invoice.InvoiceDate, invoice.DueDate, invoice.Amount, invoice.PaidAmount,
            invoice.Amount - invoice.PaidAmount, invoice.Status, invoice.Notes, invoice.CreatedAt));
    }
}
