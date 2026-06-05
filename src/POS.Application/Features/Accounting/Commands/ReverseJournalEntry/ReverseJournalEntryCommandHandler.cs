using MediatR;
using Microsoft.EntityFrameworkCore;
using POS.Application.Common;
using POS.Application.DTOs.Accounting;
using POS.Domain.Entities;
using POS.Domain.Interfaces;
using POS.Infrastructure.Persistence;
using POS.Shared.Enums;

namespace POS.Application.Features.Accounting.Commands.ReverseJournalEntry;

public sealed class ReverseJournalEntryCommandHandler(
    AppDbContext db,
    IUnitOfWork unitOfWork) : IRequestHandler<ReverseJournalEntryCommand, Result<JournalEntryDto>>
{
    public async Task<Result<JournalEntryDto>> Handle(
        ReverseJournalEntryCommand request,
        CancellationToken cancellationToken)
    {
        var original = await db.JournalEntries
            .Include(e => e.Lines).ThenInclude(l => l.Account)
            .Include(e => e.FiscalPeriod)
            .FirstOrDefaultAsync(e => e.Id == request.EntryId, cancellationToken);

        if (original is null)
            return Result<JournalEntryDto>.Failure("Journal entry not found.");

        if (original.Status != JournalEntryStatus.Posted)
            return Result<JournalEntryDto>.Failure("Only posted entries can be reversed.");

        if (original.Reversal is not null)
            return Result<JournalEntryDto>.Failure("Entry has already been reversed.");

        var period = await db.FiscalPeriods
            .FirstOrDefaultAsync(p => p.Status == FiscalPeriodStatus.Open, cancellationToken)
            ?? original.FiscalPeriod;

        var reversalNumber = await GenerateEntryNumberAsync(period, cancellationToken);

        var reversal = new JournalEntry
        {
            EntryNumber    = reversalNumber,
            FiscalPeriodId = period.Id,
            Description    = $"Reversal of {original.EntryNumber}: {request.Reason}",
            Reference      = "REVERSAL",
            ReferenceId    = original.Id,
            CreatedBy      = request.ReversedBy,
            Status         = JournalEntryStatus.Posted,
            PostedAt       = DateTime.UtcNow,
            ReversalOfId   = original.Id,
            Lines = original.Lines.Select((l, i) => new JournalEntryLine
            {
                AccountId   = l.AccountId,
                Description = $"Reversal: {l.Description}",
                Debit       = l.Credit,
                Credit      = l.Debit,
                LineOrder   = i + 1
            }).ToList()
        };

        original.Status = JournalEntryStatus.Reversed;

        await db.JournalEntries.AddAsync(reversal, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);

        return Result<JournalEntryDto>.Success(new JournalEntryDto(
            reversal.Id, reversal.EntryNumber, reversal.FiscalPeriodId, period.Name,
            reversal.Description, reversal.Reference, reversal.ReferenceId, reversal.Status,
            reversal.CreatedBy, reversal.PostedAt, reversal.CreatedAt,
            reversal.Lines.Sum(l => l.Debit), reversal.Lines.Sum(l => l.Credit),
            reversal.Lines.Select(l => new JournalEntryLineDto(
                l.Id, l.AccountId, original.Lines.First(ol => ol.AccountId == l.AccountId).Account.AccountCode,
                original.Lines.First(ol => ol.AccountId == l.AccountId).Account.AccountName,
                l.Description, l.Debit, l.Credit, l.LineOrder))
             .OrderBy(l => l.LineOrder).ToList().AsReadOnly()));
    }

    private async Task<string> GenerateEntryNumberAsync(
        Domain.Entities.FiscalPeriod period, CancellationToken ct)
    {
        var count = await db.JournalEntries
            .CountAsync(e => e.FiscalPeriodId == period.Id, ct);

        return $"JE-{period.Year}{period.Month:D2}-{(count + 1):D4}";
    }
}
