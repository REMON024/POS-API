using POS.Shared.Enums;

namespace POS.Application.DTOs.Accounting;

public record DailySalesSummaryDto(
    DateTime                             Date,
    int                                  TotalTransactions,
    decimal                              GrossSales,
    decimal                              TotalDiscounts,
    decimal                              TotalReturns,
    decimal                              NetSales,
    decimal                              TotalTax,
    decimal                              NetRevenue,
    decimal                              TotalCOGS,
    decimal                              GrossProfit,
    IReadOnlyList<PaymentBreakdownDto>   PaymentBreakdown,
    IReadOnlyList<HourlySalesDto>        HourlySales);

public record PaymentBreakdownDto(PaymentMethod Method, int Count, decimal Amount);
public record HourlySalesDto(int Hour, int Transactions, decimal Amount);
