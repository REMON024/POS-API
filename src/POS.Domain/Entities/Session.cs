namespace POS.Domain.Entities;

public class Session
{
    public Guid     Id             { get; set; } = Guid.NewGuid();
    public string   UserId         { get; set; } = string.Empty;
    public Guid?    CounterId      { get; set; }
    public string   Token          { get; set; } = string.Empty;
    public short    FailedAttempts { get; set; } = 0;
    public DateTime ExpiresAt      { get; set; }
    public DateTime CreatedAt      { get; set; } = DateTime.UtcNow;

    // Navigation
    public ApplicationUser User    { get; set; } = null!;
    public Counter?        Counter { get; set; }
}
