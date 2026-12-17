namespace ReadMoreBooks.Models;

public class Author
{
    public int AuthorId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Biography { get; set; }
    public DateTime DateOfBirth { get; set; }

    // Convention navigation property for one-to-many relationship
    public ICollection<Book> Books { get; set; } = new List<Book>();
}
