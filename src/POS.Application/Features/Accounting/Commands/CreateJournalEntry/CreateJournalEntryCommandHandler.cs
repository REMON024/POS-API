using MediatR;
using Microsoft.EntityFrameworkCore;
using POS.Application.Common;
using POS.Application.DTOs.Accounting;
using POS.Domain.Entities;
using POS.Domain.Interfaces;
using POS.Infrastructure.Persistence;
using POS.Shared.Enums;

namespace POS.Application.Features.Accounting.Commands.CreateJournalEntry;

public sealed class CreateJournalEntryCommandHandler(
    AppDbContext db,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateJournalEntryCommand, Result<JournalEntryDto>>
{
    public async Task<Result<JournalEntryDto>> Handle(
        CreateJournalEntryCommand request,
        CancellationToken cancellationToken)
    {
        var period = await db.FiscalPeriods
            .FirstOrDefaultAsync(p => p.Id == request.FiscalPeriodId, cancellationToken);

        if (period is null)
            return Result<JournalEntryDto>.Failure("Fiscal period not found.");

        if (period.Status != FiscalPeriodStatus.Open)
            return Result<JournalEntryDto>.Failure($"Fiscal period is {period.Status} and cannot accept new entries.");

        var totalDebit  = request.Lines.Sum(l => l.Debit);
        var totalCredit = request.Lines.Sum(l => l.Credit);

        if (Math.Abs(totalDebit - totalCredit) > 0.01m)
            return Result<JournalEntryDto>.Failure(
                $"Journal entry is unbalanced. Debit: {totalDebit:F2}, Credit: {totalCredit:F2}.");

        var accountIds  = request.Lines.Select(l => l.AccountId).Distinct().ToList();
        var validAccIds = await db.ChartOfAccounts
            .Where(a => accountIds.Contains(a.Id) && a.IsActive)
            .Select(a => a.Id)
            .ToListAsync(cancellationToken);

        var invalidIds = accountIds.Except(validAccIds).ToList();
        if (invalidIds.Count != 0)
            return Result<JournalEntryDto>.Failure(
                $"Invalid or inactive account IDs: {string.Join(", ", invalidIds)}.");

        var entryNumber = await GenerateEntryNumberAsync(period, cancellationToken);

        var entry = new JournalEntry
        {
            EntryNumber    = entryNumber,
            FiscalPeriodId = request.FiscalPeriodId,
            Description    = request.Description,
            Reference      = request.Reference,
            ReferenceId    = request.ReferenceId,
            CreatedBy      = request.CreatedBy,
            Lines = request.Lines.Select((l, i) => new JournalEntryLine
            {
                AccountId   = l.AccountId,
                Description = l.Description,
                Debit       = l.Debit,
                Credit      = l.Credit,
                LineOrder   = i + 1
            }).ToList()
        };

        await db.JournalEntries.AddAsync(entry, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);

        await db.Entry(entry).Collection(e => e.Lines).Query()
            .Include(l => l.Account)
            .LoadAsync(cancellationToken);

        return Result<JournalEntryDto>.Success(ToDto(entry, period.Name));
    }

    private async Task<string> GenerateEntryNumberAsync(
        Domain.Entities.FiscalPeriod period, CancellationToken ct)
    {
        var count = await db.JournalEntries
            .CountAsync(e => e.FiscalPeriodId == period.Id, ct);

        return $"JE-{period.Year}{period.Month:D2}-{(count + 1):D4}";
    }

    private static JournalEntryDto ToDto(JournalEntry e, string periodName) => new(
        e.Id, e.EntryNumber, e.FiscalPeriodId, periodName, e.Description,
        e.Reference, e.ReferenceId, e.Status, e.CreatedBy, e.PostedAt, e.CreatedAt,
        e.Lines.Sum(l => l.Debit), e.Lines.Sum(l => l.Credit),
        e.Lines.Select((l, _) => new JournalEntryLineDto(
            l.Id, l.AccountId, l.Account.AccountCode, l.Account.AccountName,
            l.Description, l.Debit, l.Credit, l.LineOrder))
         .OrderBy(l => l.LineOrder).ToList().AsReadOnly());
}
