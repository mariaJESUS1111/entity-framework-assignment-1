using Microsoft.EntityFrameworkCore;
using ReadMoreBooks.Data;
using ReadMoreBooks.Models;

using var context = new ReadMoreBooksContext();

// 1. Create the database and tables based on EF Core conventions
bool created = context.Database.EnsureCreated();
Console.WriteLine(created
    ? "Database 'ReadMoreBooksDb' was newly created."
    : "Database 'ReadMoreBooksDb' already exists.");

// 2. Seed initial data if empty so we can verify tables & relationships
if (!context.Categories.Any() && !context.Authors.Any() && !context.Books.Any())
{
    var fiction = new Category
    {
        Name = "Fiction",
        Description = "Novels and literary works",
        IsActive = true
    };

    var author = new Author
    {
        FirstName = "Naguib",
        LastName = "Mahfouz",
        Email = "naguib.mahfouz@example.com",
        Biography = "Nobel laureate Egyptian writer.",
        DateOfBirth = new DateTime(1911, 12, 11)
    };

    var book = new Book
    {
        Title = "Palace Walk",
        ISBN = "978-0385264662",
        Price = 14.99m,
        Pages = 496,
        PublishedYear = 1956,
        IsInStock = true,
        Author = author,
        Category = fiction
    };

    context.Books.Add(book);
    context.SaveChanges();
    Console.WriteLine("Sample records inserted.");
}

// 3. Query back to confirm tables, columns, and foreign keys work as expected
var booksInDb = context.Books
    .Include(b => b.Author)
    .Include(b => b.Category)
    .ToList();

Console.WriteLine($"\nTotal books in database: {booksInDb.Count}");
foreach (var b in booksInDb)
{
    Console.WriteLine(
        $"- [{b.BookId}] {b.Title} | ISBN: {b.ISBN} | ${b.Price} | {b.Pages} pp. ({b.PublishedYear}) | " +
        $"InStock: {b.IsInStock} | Author: {b.Author.FirstName} {b.Author.LastName} | Category: {b.Category.Name}");
}
