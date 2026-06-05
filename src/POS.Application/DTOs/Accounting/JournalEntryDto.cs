using POS.Shared.Enums;

namespace POS.Application.DTOs.Accounting;

public record JournalEntryDto(
    Guid                     Id,
    string                   EntryNumber,
    Guid                     FiscalPeriodId,
    string                   FiscalPeriodName,
    string                   Description,
    string?                  Reference,
    Guid?                    ReferenceId,
    JournalEntryStatus       Status,
    string                   CreatedBy,
    DateTime?                PostedAt,
    DateTime                 CreatedAt,
    decimal                  TotalDebit,
    decimal                  TotalCredit,
    IReadOnlyList<JournalEntryLineDto> Lines);

public record JournalEntryLineDto(
    Guid    Id,
    Guid    AccountId,
    string  AccountCode,
    string  AccountName,
    string? Description,
    decimal Debit,
    decimal Credit,
    int     LineOrder);
