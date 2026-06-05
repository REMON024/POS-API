namespace POS.Application.DTOs.Accounting;

public record TaxReportDto(
    int                              Year,
    int                              Month,
    string                           PeriodName,
    IReadOnlyList<TaxReportLineDto>  Lines,
    decimal                          TotalTaxableAmount,
    decimal                          TotalTaxCollected);

public record TaxReportLineDto(
    string  TaxType,
    decimal Rate,
    decimal TaxableAmount,
    decimal TaxAmount,
    int     TransactionCount);
