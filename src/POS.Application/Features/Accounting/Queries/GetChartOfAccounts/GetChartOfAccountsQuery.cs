using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.Accounting;

namespace POS.Application.Features.Accounting.Queries.GetChartOfAccounts;

public sealed record GetChartOfAccountsQuery(bool ActiveOnly = true)
    : IRequest<Result<IReadOnlyList<ChartOfAccountDto>>>;
