namespace POS.Shared.Extensions;

public static class DateTimeExtensions
{
    public static bool IsExpired(this DateTime? expiry) =>
        expiry.HasValue && expiry.Value < DateTime.UtcNow;

    public static bool IsExpired(this DateTimeOffset? expiry) =>
        expiry.HasValue && expiry.Value < DateTimeOffset.UtcNow;

    public static bool IsActive(this DateTime? starts, DateTime? ends)
    {
        var now = DateTime.UtcNow;
        var afterStart = !starts.HasValue || starts.Value <= now;
        var beforeEnd  = !ends.HasValue   || ends.Value   >= now;
        return afterStart && beforeEnd;
    }

    public static string ToOrderDateLabel(this DateTime date) =>
        date.ToString("yyyy-MM-dd");

    public static string ToReceiptTimestamp(this DateTime date) =>
        date.ToString("dd/MM/yyyy HH:mm:ss");
}
