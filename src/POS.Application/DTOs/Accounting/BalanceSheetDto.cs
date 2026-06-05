namespace POS.Application.DTOs.Accounting;

public record BalanceSheetDto(
    DateTime                             AsOf,
    IReadOnlyList<BalanceSheetLineDto>   AssetLines,
    IReadOnlyList<BalanceSheetLineDto>   LiabilityLines,
    IReadOnlyList<BalanceSheetLineDto>   EquityLines,
    decimal                              TotalAssets,
    decimal                              TotalLiabilities,
    decimal                              TotalEquity);

public record BalanceSheetLineDto(
    string  AccountCode,
    string  AccountName,
    decimal Balance);
