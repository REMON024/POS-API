using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.Accounting;

namespace POS.Application.Features.Accounting.Queries.GetBalanceSheet;

public sealed record GetBalanceSheetQuery(DateTime AsOf) : IRequest<Result<BalanceSheetDto>>;
