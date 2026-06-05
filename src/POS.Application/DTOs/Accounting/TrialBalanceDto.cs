using POS.Shared.Enums;

namespace POS.Application.DTOs.Accounting;

public record TrialBalanceDto(
    int                         Year,
    int                         Month,
    string                      PeriodName,
    IReadOnlyList<TrialBalanceLineDto> Lines,
    decimal                     TotalDebit,
    decimal                     TotalCredit);

public record TrialBalanceLineDto(
    string         AccountCode,
    string         AccountName,
    AccountType    AccountType,
    decimal        TotalDebit,
    decimal        TotalCredit,
    decimal        Balance);
