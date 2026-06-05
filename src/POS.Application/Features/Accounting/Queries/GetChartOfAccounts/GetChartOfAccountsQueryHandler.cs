using MediatR;
using Microsoft.EntityFrameworkCore;
using POS.Application.Common;
using POS.Application.DTOs.Accounting;
using POS.Infrastructure.Persistence;

namespace POS.Application.Features.Accounting.Queries.GetChartOfAccounts;

public sealed class GetChartOfAccountsQueryHandler(AppDbContext db)
    : IRequestHandler<GetChartOfAccountsQuery, Result<IReadOnlyList<ChartOfAccountDto>>>
{
    public async Task<Result<IReadOnlyList<ChartOfAccountDto>>> Handle(
        GetChartOfAccountsQuery request,
        CancellationToken cancellationToken)
    {
        var query = db.ChartOfAccounts.AsQueryable();

        if (request.ActiveOnly)
            query = query.Where(a => a.IsActive);

        var accounts = await query
            .OrderBy(a => a.AccountCode)
            .Select(a => new ChartOfAccountDto(
                a.Id, a.AccountCode, a.AccountName, a.AccountType, a.AccountSubType,
                a.ParentId, a.Description, a.IsActive, a.IsSystemAccount))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<ChartOfAccountDto>>.Success(accounts.AsReadOnly());
    }
}
