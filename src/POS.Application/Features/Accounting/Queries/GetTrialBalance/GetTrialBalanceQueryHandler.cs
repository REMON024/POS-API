using MediatR;
using Microsoft.EntityFrameworkCore;
using POS.Application.Common;
using POS.Application.DTOs.Accounting;
using POS.Infrastructure.Persistence;
using POS.Shared.Enums;

namespace POS.Application.Features.Accounting.Queries.GetTrialBalance;

public sealed class GetTrialBalanceQueryHandler(AppDbContext db)
    : IRequestHandler<GetTrialBalanceQuery, Result<TrialBalanceDto>>
{
    public async Task<Result<TrialBalanceDto>> Handle(
        GetTrialBalanceQuery request,
        CancellationToken cancellationToken)
    {
        var period = await db.FiscalPeriods
            .FirstOrDefaultAsync(p => p.Id == request.PeriodId, cancellationToken);

        if (period is null)
            return Result<TrialBalanceDto>.Failure("Fiscal period not found.");

        var lines = await db.JournalEntryLines
            .Where(l => l.JournalEntry.FiscalPeriodId == request.PeriodId &&
                        l.JournalEntry.Status == JournalEntryStatus.Posted)
            .GroupBy(l => new { l.AccountId, l.Account.AccountCode, l.Account.AccountName, l.Account.AccountType })
            .Select(g => new TrialBalanceLineDto(
                g.Key.AccountCode,
                g.Key.AccountName,
                g.Key.AccountType,
                g.Sum(l => l.Debit),
                g.Sum(l => l.Credit),
                g.Sum(l => l.Debit) - g.Sum(l => l.Credit)))
            .OrderBy(l => l.AccountCode)
            .ToListAsync(cancellationToken);

        return Result<TrialBalanceDto>.Success(new TrialBalanceDto(
            period.Year, period.Month, period.Name,
            lines.AsReadOnly(),
            lines.Sum(l => l.TotalDebit),
            lines.Sum(l => l.TotalCredit)));
    }
}
