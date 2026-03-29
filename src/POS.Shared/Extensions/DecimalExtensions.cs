namespace POS.Shared.Extensions;

public static class DecimalExtensions
{
    /// <summary>Rounds to 2 decimal places for currency storage.</summary>
    public static decimal ToMoney(this decimal value) =>
        Math.Round(value, 2, MidpointRounding.AwayFromZero);

    /// <summary>Applies a percentage discount and returns the discount amount.</summary>
    public static decimal PercentageOf(this decimal value, decimal percentage) =>
        (value * percentage / 100m).ToMoney();

    /// <summary>Calculates tax amount from a pre-tax amount and a tax rate (e.g. 15.00 for 15%).</summary>
    public static decimal TaxAmount(this decimal amount, decimal taxRatePercent) =>
        (amount * taxRatePercent / 100m).ToMoney();

    public static decimal ApplyDiscount(this decimal price, decimal discountAmount) =>
        Math.Max(0, price - discountAmount).ToMoney();

    public static bool IsPositive(this decimal value) => value > 0;
    public static bool IsZeroOrPositive(this decimal value) => value >= 0;
}
