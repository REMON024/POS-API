using MediatR;
using Microsoft.EntityFrameworkCore;
using POS.Application.Common;
using POS.Application.DTOs.Accounting;
using POS.Domain.Interfaces;
using POS.Infrastructure.Persistence;
using POS.Shared.Enums;

namespace POS.Application.Features.Accounting.Commands.PostJournalEntry;

public sealed class PostJournalEntryCommandHandler(
    AppDbContext db,
    IUnitOfWork unitOfWork) : IRequestHandler<PostJournalEntryCommand, Result<JournalEntryDto>>
{
    public async Task<Result<JournalEntryDto>> Handle(
        PostJournalEntryCommand request,
        CancellationToken cancellationToken)
    {
        var entry = await db.JournalEntries
            .Include(e => e.Lines).ThenInclude(l => l.Account)
            .Include(e => e.FiscalPeriod)
            .FirstOrDefaultAsync(e => e.Id == request.EntryId, cancellationToken);

        if (entry is null)
            return Result<JournalEntryDto>.Failure("Journal entry not found.");

        if (entry.Status != JournalEntryStatus.Draft)
            return Result<JournalEntryDto>.Failure($"Entry is already {entry.Status}.");

        if (entry.FiscalPeriod.Status != FiscalPeriodStatus.Open)
            return Result<JournalEntryDto>.Failure("Cannot post to a closed or locked fiscal period.");

        entry.Status   = JournalEntryStatus.Posted;
        entry.PostedAt = DateTime.UtcNow;

        await unitOfWork.CommitAsync(cancellationToken);

        return Result<JournalEntryDto>.Success(new JournalEntryDto(
            entry.Id, entry.EntryNumber, entry.FiscalPeriodId, entry.FiscalPeriod.Name,
            entry.Description, entry.Reference, entry.ReferenceId, entry.Status,
            entry.CreatedBy, entry.PostedAt, entry.CreatedAt,
            entry.Lines.Sum(l => l.Debit), entry.Lines.Sum(l => l.Credit),
            entry.Lines.Select(l => new JournalEntryLineDto(
                l.Id, l.AccountId, l.Account.AccountCode, l.Account.AccountName,
                l.Description, l.Debit, l.Credit, l.LineOrder))
             .OrderBy(l => l.LineOrder).ToList().AsReadOnly()));
    }
}
