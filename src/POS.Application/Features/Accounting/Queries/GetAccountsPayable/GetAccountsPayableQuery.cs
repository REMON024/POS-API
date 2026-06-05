using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.Accounting;

namespace POS.Application.Features.Accounting.Queries.GetAccountsPayable;

public sealed record GetAccountsPayableQuery(bool OverdueOnly = false)
    : IRequest<Result<IReadOnlyList<SupplierInvoiceDto>>>;
