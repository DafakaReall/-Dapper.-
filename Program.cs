using System.Text;
using LibraryEf;
using LibraryRatingsDapper;
using Microsoft.EntityFrameworkCore;
using TasksDapper;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

const string connString = "Server=(localdb)\\MSSQLLocalDB;Database=LibraryLabDb;Trusted_Connection=True;TrustServerCertificate=True;";

var options = new DbContextOptionsBuilder<LibraryDbContext>().UseSqlServer(connString).Options;
await using var db = new LibraryDbContext(options);

Console.WriteLine("=== 1. Книги автора (Id=1) ===");
await LibraryService.PrintBooksByAuthorAsync(db, 1);

Console.WriteLine("=== 2. Видалення найдешевшої книги в категорії 3 ===");
var deleted = await LibraryService.DeleteCheapestBookInCategoryAsync(db, 3);
Console.WriteLine($"Видалено: {deleted}");

Console.WriteLine("=== 3. Підняття цін на 5% ===");
await LibraryService.IncreaseAllPricesAsync(db, 5m);

Console.WriteLine("=== 4. Книги в діапазоні 50..100$ ===");
var ranged = await LibraryService.GetBooksInPriceRangeAsync(db, 50m, 100m);
foreach (var b in ranged) Console.WriteLine($"{b.Title} — {b.Price:F2}$");

Console.WriteLine("=== 5. Кількість книг за авторами ===");
var counts = await LibraryService.GetBookCountsByAuthorAsync(db);
foreach (var c in counts) Console.WriteLine($"{c.AuthorId}: {c.AuthorName} — {c.BooksCount}");

Console.WriteLine("=== Додатково 1: Dapper CRUD для завдань ===");
var taskRepo = new TaskRepository(connString);
var taskId = await taskRepo.CreateAsync(new TaskModel
{
    Title = "Здати лабораторну",
    Description = "EF Core + Dapper",
    DueDate = DateTime.Today.AddDays(2),
    IsCompleted = false
});
var created = await taskRepo.GetByIdAsync(taskId);
if (created is not null)
{
    created.IsCompleted = true;
    await taskRepo.UpdateAsync(created);
}
Console.WriteLine($"Завдань у базі: {(await taskRepo.GetAllAsync()).Count()}");
await taskRepo.DeleteAsync(taskId);

Console.WriteLine("=== Додатково 2: Dapper рейтинги книг ===");
var ratingService = new LibraryRatingService(connString);
await ratingService.AddOrUpdateRatingAsync(1, 2, 5);
Console.WriteLine($"Середній рейтинг книги #1: {await ratingService.GetAverageRatingAsync(1):F2}");
foreach (var top in await ratingService.GetTop5BooksAsync())
    Console.WriteLine($"{top.Title} ({top.AuthorName}) — {top.AverageRating:F2} [{top.RatingsCount} оцінок]");