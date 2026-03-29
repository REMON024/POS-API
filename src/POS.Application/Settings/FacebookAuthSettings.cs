namespace POS.Application.Settings;

public sealed class FacebookAuthSettings
{
    public const string SectionName = "Authentication:Facebook";

    public string AppId { get; init; } = string.Empty;
    public string AppSecret { get; init; } = string.Empty;
}
