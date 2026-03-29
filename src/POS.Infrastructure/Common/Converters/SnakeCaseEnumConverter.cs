using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace POS.Infrastructure.Common.Converters;

/// <summary>
/// Converts a C# PascalCase enum to a snake_case string for PostgreSQL storage,
/// matching the PostgreSQL enum type values defined in the schema.
/// e.g. InventoryStaff ↔ "inventory_staff"
/// </summary>
public sealed class SnakeCaseEnumConverter<T> : ValueConverter<T, string>
    where T : struct, Enum
{
    public SnakeCaseEnumConverter()
        : base(
            v => Regex.Replace(v.ToString(), "(?<=[a-z0-9])([A-Z])", "_$1").ToLower(),
            v => Enum.Parse<T>(v.Replace("_", ""), ignoreCase: true))
    {
    }
}
