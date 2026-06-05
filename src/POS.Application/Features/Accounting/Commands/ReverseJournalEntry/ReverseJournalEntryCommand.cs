using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.Accounting;

namespace POS.Application.Features.Accounting.Commands.ReverseJournalEntry;

public sealed record ReverseJournalEntryCommand(
    Guid   EntryId,
    string ReversedBy,
    string Reason) : IRequest<Result<JournalEntryDto>>;
