using POS.Shared.Enums;

namespace POS.Application.DTOs.Accounting;

public record GeneralLedgerDto(
    Guid                              AccountId,
    string                            AccountCode,
    string                            AccountName,
    AccountType                       AccountType,
    decimal                           OpeningBalance,
    IReadOnlyList<LedgerTransactionDto> Transactions,
    decimal                           ClosingBalance);

public record LedgerTransactionDto(
    DateTime CreatedAt,
    string   EntryNumber,
    string   Description,
    decimal  Debit,
    decimal  Credit,
    decimal  RunningBalance);
