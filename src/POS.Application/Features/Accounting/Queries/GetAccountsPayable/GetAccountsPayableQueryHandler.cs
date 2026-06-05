using MediatR;
using Microsoft.EntityFrameworkCore;
using POS.Application.Common;
using POS.Application.DTOs.Accounting;
using POS.Infrastructure.Persistence;
using POS.Shared.Enums;

namespace POS.Application.Features.Accounting.Queries.GetAccountsPayable;

public sealed class GetAccountsPayableQueryHandler(AppDbContext db)
    : IRequestHandler<GetAccountsPayableQuery, Result<IReadOnlyList<SupplierInvoiceDto>>>
{
    public async Task<Result<IReadOnlyList<SupplierInvoiceDto>>> Handle(
        GetAccountsPayableQuery request,
        CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;

        var query = db.SupplierInvoices
            .Where(i => i.Status != SupplierInvoiceStatus.Paid &&
                        i.Status != SupplierInvoiceStatus.Cancelled);

        if (request.OverdueOnly)
            query = query.Where(i => i.DueDate < now);

        var invoices = await query
            .OrderBy(i => i.DueDate)
            .Select(i => new SupplierInvoiceDto(
                i.Id, i.PurchaseOrderId, i.InvoiceNumber, i.SupplierName,
                i.InvoiceDate, i.DueDate, i.Amount, i.PaidAmount,
                i.Amount - i.PaidAmount, i.Status, i.Notes, i.CreatedAt))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<SupplierInvoiceDto>>.Success(invoices.AsReadOnly());
    }
}
