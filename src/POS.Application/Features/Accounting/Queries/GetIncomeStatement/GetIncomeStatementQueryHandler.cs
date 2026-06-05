using MediatR;
using Microsoft.EntityFrameworkCore;
using POS.Application.Common;
using POS.Application.DTOs.Accounting;
using POS.Infrastructure.Persistence;
using POS.Shared.Enums;

namespace POS.Application.Features.Accounting.Queries.GetIncomeStatement;

public sealed class GetIncomeStatementQueryHandler(AppDbContext db)
    : IRequestHandler<GetIncomeStatementQuery, Result<IncomeStatementDto>>
{
    public async Task<Result<IncomeStatementDto>> Handle(
        GetIncomeStatementQuery request,
        CancellationToken cancellationToken)
    {
        var period = await db.FiscalPeriods
            .FirstOrDefaultAsync(p => p.Id == request.PeriodId, cancellationToken);

        if (period is null)
            return Result<IncomeStatementDto>.Failure("Fiscal period not found.");

        var accountBalances = await db.JournalEntryLines
            .Where(l => l.JournalEntry.FiscalPeriodId == request.PeriodId &&
                        l.JournalEntry.Status == JournalEntryStatus.Posted)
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
                NetBalance = g.Sum(l => l.Credit) - g.Sum(l => l.Debit)
            })
            .ToListAsync(cancellationToken);

        var revenueLines = accountBalances
            .Where(a => a.AccountType == AccountType.Revenue)
            .Select(a => new IncomeStatementLineDto(a.AccountCode, a.AccountName, a.NetBalance))
            .OrderBy(l => l.AccountCode)
            .ToList();

        var expenseLines = accountBalances
            .Where(a => a.AccountType == AccountType.Expense)
            .Select(a => new IncomeStatementLineDto(a.AccountCode, a.AccountName, -a.NetBalance))
            .OrderBy(l => l.AccountCode)
            .ToList();

        var totalRevenue  = revenueLines.Sum(l => l.Amount);
        var totalExpenses = expenseLines.Sum(l => l.Amount);

        var cogsLine = expenseLines
            .FirstOrDefault(l => l.AccountCode.StartsWith("5001"));
        var grossProfit = totalRevenue - (cogsLine?.Amount ?? 0);

        return Result<IncomeStatementDto>.Success(new IncomeStatementDto(
            period.Year, period.Month, period.Name,
            revenueLines.AsReadOnly(),
            expenseLines.AsReadOnly(),
            totalRevenue, totalExpenses,
            grossProfit,
            totalRevenue - totalExpenses));
    }
}
