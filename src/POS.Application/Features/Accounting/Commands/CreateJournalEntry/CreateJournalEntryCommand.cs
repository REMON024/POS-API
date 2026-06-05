using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.Accounting;

namespace POS.Application.Features.Accounting.Commands.CreateJournalEntry;

public sealed record CreateJournalEntryCommand(
    Guid                            FiscalPeriodId,
    string                          Description,
    string?                         Reference,
    Guid?                           ReferenceId,
    string                          CreatedBy,
    IReadOnlyList<JournalLineInput> Lines) : IRequest<Result<JournalEntryDto>>;

public sealed record JournalLineInput(
    Guid    AccountId,
    string? Description,
    decimal Debit,
    decimal Credit);
