using MediatR;
using Microsoft.EntityFrameworkCore;
using POS.Application.Common;
using POS.Application.DTOs.Accounting;
using POS.Infrastructure.Persistence;
using POS.Shared.Enums;

namespace POS.Application.Features.Accounting.Queries.GetGeneralLedger;

public sealed class GetGeneralLedgerQueryHandler(AppDbContext db)
    : IRequestHandler<GetGeneralLedgerQuery, Result<GeneralLedgerDto>>
{
    public async Task<Result<GeneralLedgerDto>> Handle(
        GetGeneralLedgerQuery request,
        CancellationToken cancellationToken)
    {
        var account = await db.ChartOfAccounts
            .FirstOrDefaultAsync(a => a.Id == request.AccountId, cancellationToken);

        if (account is null)
            return Result<GeneralLedgerDto>.Failure("Account not found.");

        var period = await db.FiscalPeriods
            .FirstOrDefaultAsync(p => p.Id == request.PeriodId, cancellationToken);

        if (period is null)
            return Result<GeneralLedgerDto>.Failure("Fiscal period not found.");

        var priorBalance = await db.JournalEntryLines
            .Where(l => l.AccountId == request.AccountId &&
                        l.JournalEntry.Status == JournalEntryStatus.Posted &&
                        l.JournalEntry.FiscalPeriod.EndDate < period.StartDate)
            .SumAsync(l => l.Debit - l.Credit, cancellationToken);

        var transactions = await db.JournalEntryLines
            .Where(l => l.AccountId == request.AccountId &&
                        l.JournalEntry.FiscalPeriodId == request.PeriodId &&
                        l.JournalEntry.Status == JournalEntryStatus.Posted)
            .OrderBy(l => l.JournalEntry.PostedAt)
            .Select(l => new
            {
                l.JournalEntry.PostedAt,
                l.JournalEntry.EntryNumber,
                l.JournalEntry.Description,
                l.Debit,
                l.Credit
            })
            .ToListAsync(cancellationToken);

        var running = priorBalance;
        var ledgerLines = transactions.Select(t =>
        {
            running += t.Debit - t.Credit;
            return new LedgerTransactionDto(
                t.PostedAt ?? DateTime.UtcNow,
                t.EntryNumber,
                t.Description,
                t.Debit,
                t.Credit,
                running);
        }).ToList();

        return Result<GeneralLedgerDto>.Success(new GeneralLedgerDto(
            account.Id, account.AccountCode, account.AccountName, account.AccountType,
            priorBalance, ledgerLines.AsReadOnly(), running));
    }
}
