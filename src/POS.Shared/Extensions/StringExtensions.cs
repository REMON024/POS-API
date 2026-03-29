using System.Text.RegularExpressions;

namespace POS.Shared.Extensions;

public static class StringExtensions
{
    public static bool IsNullOrEmpty(this string? value) =>
        string.IsNullOrEmpty(value);

    public static bool IsNullOrWhiteSpace(this string? value) =>
        string.IsNullOrWhiteSpace(value);

    public static string ToSnakeCase(this string value) =>
        Regex.Replace(value, "(?<=[a-z0-9])([A-Z])", "_$1").ToLower();

    public static string ToPascalCase(this string value) =>
        string.Concat(value.Split('_')
            .Select(w => w.Length > 0
                ? char.ToUpper(w[0]) + w[1..].ToLower()
                : w));

    public static string Truncate(this string value, int maxLength) =>
        value.Length <= maxLength ? value : value[..maxLength];

    public static string MaskEmail(this string email)
    {
        var at = email.IndexOf('@');
        if (at <= 1) return email;
        return email[0] + new string('*', at - 1) + email[at..];
    }

    public static bool IsValidBarcode(this string? value) =>
        !string.IsNullOrWhiteSpace(value) && Regex.IsMatch(value, @"^[A-Za-z0-9\-\.\/\s]{4,100}$");
}
