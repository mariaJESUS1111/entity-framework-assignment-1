namespace ReadMoreBooks.Models;

public class Category
{
    public int CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }

    // Convention navigation property for one-to-many relationship
    public ICollection<Book> Books { get; set; } = new List<Book>();
}
