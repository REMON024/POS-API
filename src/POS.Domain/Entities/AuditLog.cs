using System.Net;

namespace POS.Domain.Entities;

public class AuditLog
{
    public Guid     Id         { get; set; } = Guid.NewGuid();
    public string?  UserId     { get; set; }
    public string   Action     { get; set; } = string.Empty;
    public string?  EntityType { get; set; }
    public Guid?    EntityId   { get; set; }
    public string?  Changes    { get; set; }              // JSON: {before:{...}, after:{...}}
    public string?  IpAddress  { get; set; }
    public DateTime CreatedAt  { get; set; } = DateTime.UtcNow;

    // Navigation
    public ApplicationUser? User { get; set; }
}
