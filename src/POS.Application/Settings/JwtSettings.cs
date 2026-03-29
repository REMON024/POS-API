namespace POS.Application.Settings;

public sealed class JwtSettings
{
    public const string SectionName = "JwtSettings";
    public const int DefaultExpiryFallback = 120;

    public string SecretKey { get; init; } = string.Empty;
    public string Issuer { get; init; } = string.Empty;
    public string Audience { get; init; } = string.Empty;
    public int ExpiryInMinutes { get; init; } = DefaultExpiryFallback;
}
