namespace POS.Domain.Entities;

public class ProductImage
{
    public Guid     Id         { get; set; } = Guid.NewGuid();
    public Guid     ProductId  { get; set; }
    public string   StorageUrl { get; set; } = string.Empty;
    public bool     IsPrimary  { get; set; } = false;
    public DateTime CreatedAt  { get; set; } = DateTime.UtcNow;

    // Navigation
    public Product Product { get; set; } = null!;
}
