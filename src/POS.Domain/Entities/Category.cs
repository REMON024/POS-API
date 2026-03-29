namespace POS.Domain.Entities;

public class Category
{
    public Guid    Id        { get; set; } = Guid.NewGuid();
    public string  Name      { get; set; } = string.Empty;
    public Guid?   ParentId  { get; set; }
    public int     SortOrder { get; set; } = 0;
    public DateTime CreatedAt{ get; set; } = DateTime.UtcNow;

    // Navigation
    public Category?             Parent   { get; set; }
    public ICollection<Category> Children { get; set; } = [];
    public ICollection<Product>  Products { get; set; } = [];
}
