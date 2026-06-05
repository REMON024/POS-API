namespace POS.Application.DTOs.Accounting;

public record IncomeStatementDto(
    int                                  Year,
    int                                  Month,
    string                               PeriodName,
    IReadOnlyList<IncomeStatementLineDto> RevenueLines,
    IReadOnlyList<IncomeStatementLineDto> ExpenseLines,
    decimal                              TotalRevenue,
    decimal                              TotalExpenses,
    decimal                              GrossProfit,
    decimal                              NetIncome);

public record IncomeStatementLineDto(
    string  AccountCode,
    string  AccountName,
    decimal Amount);
