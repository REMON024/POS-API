using MediatR;
using Microsoft.EntityFrameworkCore;
using POS.Application.Common;
using POS.Application.DTOs.Accounting;
using POS.Infrastructure.Persistence;
using POS.Shared.Enums;

namespace POS.Application.Features.Accounting.Queries.GetBalanceSheet;

public sealed class GetBalanceSheetQueryHandler(AppDbContext db)
    : IRequestHandler<GetBalanceSheetQuery, Result<BalanceSheetDto>>
{
    public async Task<Result<BalanceSheetDto>> Handle(
        GetBalanceSheetQuery request,
        CancellationToken cancellationToken)
    {
        var asOfUtc = DateTime.SpecifyKind(request.AsOf, DateTimeKind.Utc);

        var balances = await db.JournalEntryLines
            .Where(l => l.JournalEntry.Status == JournalEntryStatus.Posted &&
                        l.JournalEntry.PostedAt <= asOfUtc)
            .GroupBy(l => new
            {
                l.AccountId,
                l.Account.AccountCode,
                l.Account.AccountName,
                l.Account.AccountType
            })
            .Select(g => new
            {
                g.Key.AccountCode,
                g.Key.AccountName,
                g.Key.AccountType,
                Balance = g.Sum(l => l.Debit) - g.Sum(l => l.Credit)
            })
            .ToListAsync(cancellationToken);

        var assetLines = balances
            .Where(b => b.AccountType == AccountType.Asset)
            .Select(b => new BalanceSheetLineDto(b.AccountCode, b.AccountName, b.Balance))
            .OrderBy(l => l.AccountCode).ToList();

        var liabilityLines = balances
            .Where(b => b.AccountType == AccountType.Liability)
            .Select(b => new BalanceSheetLineDto(b.AccountCode, b.AccountName, -b.Balance))
            .OrderBy(l => l.AccountCode).ToList();

        var equityLines = balances
            .Where(b => b.AccountType == AccountType.Equity)
            .Select(b => new BalanceSheetLineDto(b.AccountCode, b.AccountName, -b.Balance))
            .OrderBy(l => l.AccountCode).ToList();

        return Result<BalanceSheetDto>.Success(new BalanceSheetDto(
            request.AsOf,
            assetLines.AsReadOnly(),
            liabilityLines.AsReadOnly(),
            equityLines.AsReadOnly(),
            assetLines.Sum(l => l.Balance),
            liabilityLines.Sum(l => l.Balance),
            equityLines.Sum(l => l.Balance)));
    }
}
