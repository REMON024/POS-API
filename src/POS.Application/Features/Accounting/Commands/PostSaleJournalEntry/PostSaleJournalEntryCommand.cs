using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.Accounting;

namespace POS.Application.Features.Accounting.Commands.PostSaleJournalEntry;

/// <summary>
/// Auto-posts double-entry journal entries when a sale order is completed.
/// Debits Cash/Card (asset) and credits Revenue + Tax Payable.
/// </summary>
public sealed record PostSaleJournalEntryCommand(
    Guid   OrderId,
    string PostedBy) : IRequest<Result<JournalEntryDto>>;
