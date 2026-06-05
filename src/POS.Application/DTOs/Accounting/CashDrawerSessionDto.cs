using POS.Shared.Enums;

namespace POS.Application.DTOs.Accounting;

public record CashDrawerSessionDto(
    Guid             Id,
    Guid             CounterId,
    string           CashierId,
    decimal          OpeningBalance,
    decimal          ExpectedClosingBalance,
    decimal?         ActualClosingBalance,
    decimal?         Variance,
    CashDrawerStatus Status,
    string?          Notes,
    DateTime         OpenedAt,
    DateTime?        ClosedAt,
    IReadOnlyList<CashDrawerTransactionDto> Transactions);

public record CashDrawerTransactionDto(
    Guid            Id,
    CashDrawerTxType Type,
    decimal         Amount,
    string?         Description,
    Guid?           OrderId,
    DateTime        CreatedAt);
