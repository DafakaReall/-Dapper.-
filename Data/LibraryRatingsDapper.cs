using Dapper;
using Microsoft.Data.SqlClient;

namespace LibraryRatingsDapper;

public record TopRatedBookDto(int BookId, string Title, string AuthorName, double AverageRating, int RatingsCount);

public class LibraryRatingService
{
    private readonly string _connectionString;
    public LibraryRatingService(string connectionString) => _connectionString = connectionString;

    // 3) Додавання або оновлення оцінки (1..5) від користувача
    public async Task AddOrUpdateRatingAsync(int customerId, int bookId, int score)
    {
        if (score is < 1 or > 5)
            throw new ArgumentOutOfRangeException(nameof(score), "Оцінка повинна бути від 1 до 5.");

        const string sql = @"
            IF EXISTS (SELECT 1 FROM dbo.Ratings WHERE CustomerId = @CustomerId AND BookId = @BookId)
                UPDATE dbo.Ratings SET Score = @Score WHERE CustomerId = @CustomerId AND BookId = @BookId;
            ELSE
                INSERT INTO dbo.Ratings (CustomerId, BookId, Score) VALUES (@CustomerId, @BookId, @Score);";

        await using var conn = new SqlConnection(_connectionString);
        await conn.ExecuteAsync(sql, new { CustomerId = customerId, BookId = bookId, Score = score });
    }

    // 4) Середній рейтинг книги за Id
    public async Task<double> GetAverageRatingAsync(int bookId)
    {
        const string sql = "SELECT AVG(CAST(Score AS FLOAT)) FROM dbo.Ratings WHERE BookId = @BookId;";
        await using var conn = new SqlConnection(_connectionString);
        return await conn.ExecuteScalarAsync<double?>(sql, new { BookId = bookId }) ?? 0.0;
    }

    // 5) Топ-5 книг із найвищим середнім рейтингом
    public async Task<IEnumerable<TopRatedBookDto>> GetTop5BooksAsync()
    {
        const string sql = @"
            SELECT TOP (5)
                b.Id AS BookId,
                b.Title,
                a.Name AS AuthorName,
                AVG(CAST(r.Score AS FLOAT)) AS AverageRating,
                COUNT(r.Id) AS RatingsCount
            FROM dbo.Books b
            JOIN dbo.Authors a ON a.Id = b.AuthorId
            JOIN dbo.Ratings r ON r.BookId = b.Id
            GROUP BY b.Id, b.Title, a.Name
            ORDER BY AverageRating DESC, RatingsCount DESC;";

        await using var conn = new SqlConnection(_connectionString);
        return await conn.QueryAsync<TopRatedBookDto>(sql);
    }
}