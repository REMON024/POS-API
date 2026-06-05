using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.Accounting;

namespace POS.Application.Features.Accounting.Commands.PostJournalEntry;

public sealed record PostJournalEntryCommand(Guid EntryId) : IRequest<Result<JournalEntryDto>>;
