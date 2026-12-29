using Microsoft.EntityFrameworkCore;

namespace LibraryEf;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public List<Book> Books { get; set; } = new();
}

public class Author
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public List<Book> Books { get; set; } = new();
}

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public decimal Price { get; set; }
    public DateTime ReleaseDate { get; set; }

    public int AuthorId { get; set; }
    public Author Author { get; set; } = null!;

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
}

public readonly record struct AuthorBookCount(int AuthorId, string AuthorName, int BooksCount);

public class LibraryDbContext : DbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options) { }

    public DbSet<Book> Books => Set<Book>();
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>().Property(b => b.Price).HasColumnType("decimal(18,2)");
    }
}

public static class LibraryService
{
    // 1) Усі книги певного автора з повною інформацією
    public static async Task PrintBooksByAuthorAsync(LibraryDbContext db, int authorId)
    {
        var books = await db.Books
            .AsNoTracking()
            .Include(b => b.Author)
            .Include(b => b.Category)
            .Where(b => b.AuthorId == authorId)
            .ToListAsync();

        foreach (var b in books)
        {
            Console.WriteLine($"{b.Title} | {b.Author.Name} | {b.Category.Name} | {b.Price:F2}$ | {b.ReleaseDate:yyyy-MM-dd}");
        }
    }

    // 2) Видалення книги з найменшою ціною в певній категорії
    public static async Task<bool> DeleteCheapestBookInCategoryAsync(LibraryDbContext db, int categoryId)
    {
        var cheapest = await db.Books
            .Where(b => b.CategoryId == categoryId)
            .OrderBy(b => b.Price)
            .FirstOrDefaultAsync();

        if (cheapest is null) return false;

        db.Books.Remove(cheapest);
        await db.SaveChangesAsync();
        return true;
    }

    // 3) Збільшення вартості всіх книг на 5%
    public static async Task IncreaseAllPricesAsync(LibraryDbContext db, decimal percent = 5m)
    {
        await db.Books.ExecuteUpdateAsync(s =>
            s.SetProperty(b => b.Price, b => Math.Round(b.Price * (1 + percent / 100m), 2)));
    }

    // 4) Перегляд книг у ціновому діапазоні (наприклад, 50..100 $)
    public static async Task<List<Book>> GetBooksInPriceRangeAsync(LibraryDbContext db, decimal minPrice, decimal maxPrice)
    {
        return await db.Books
            .AsNoTracking()
            .Include(b => b.Author)
            .Include(b => b.Category)
            .Where(b => b.Price >= minPrice && b.Price <= maxPrice)
            .OrderBy(b => b.Price)
            .ToListAsync();
    }

    // 5) Підрахунок кількості книг кожного автора (структура AuthorBookCount)
    public static async Task<List<AuthorBookCount>> GetBookCountsByAuthorAsync(LibraryDbContext db)
    {
        return await db.Authors
            .AsNoTracking()
            .Select(a => new AuthorBookCount(a.Id, a.Name, a.Books.Count))
            .ToListAsync();
    }
}