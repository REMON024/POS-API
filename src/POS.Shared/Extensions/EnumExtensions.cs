using System.Text.RegularExpressions;

namespace POS.Shared.Extensions;

public static class EnumExtensions
{
    /// <summary>
    /// Converts a PascalCase enum name to snake_case for PostgreSQL enum storage.
    /// e.g. InventoryStaff → inventory_staff
    /// </summary>
    public static string ToSnakeCase(this Enum value) =>
        Regex.Replace(value.ToString(), "(?<=[a-z0-9])([A-Z])", "_$1").ToLower();

    /// <summary>
    /// Parses a snake_case string (from PostgreSQL) back to the C# enum.
    /// e.g. "inventory_staff" → UserRole.InventoryStaff
    /// </summary>
    public static T FromSnakeCase<T>(string value) where T : struct, Enum =>
        Enum.Parse<T>(value.Replace("_", ""), ignoreCase: true);

    public static bool IsIn<T>(this T value, params T[] values) where T : Enum =>
        values.Contains(value);
}
