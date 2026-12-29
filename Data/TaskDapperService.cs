using Dapper;
using Microsoft.Data.SqlClient;

namespace TasksDapper;

public class TaskModel
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public DateTime DueDate { get; set; }
    public bool IsCompleted { get; set; }
}

public class TaskRepository
{
    private readonly string _connectionString;
    public TaskRepository(string connectionString) => _connectionString = connectionString;

    public async Task<int> CreateAsync(TaskModel task)
    {
        const string sql = @"
            INSERT INTO dbo.Tasks (Title, Description, DueDate, IsCompleted)
            VALUES (@Title, @Description, @DueDate, @IsCompleted);
            SELECT CAST(SCOPE_IDENTITY() AS int);";

        await using var conn = new SqlConnection(_connectionString);
        return await conn.ExecuteScalarAsync<int>(sql, task);
    }

    public async Task<IEnumerable<TaskModel>> GetAllAsync()
    {
        const string sql = "SELECT Id, Title, Description, DueDate, IsCompleted FROM dbo.Tasks ORDER BY DueDate;";
        await using var conn = new SqlConnection(_connectionString);
        return await conn.QueryAsync<TaskModel>(sql);
    }

    public async Task<TaskModel?> GetByIdAsync(int id)
    {
        const string sql = "SELECT Id, Title, Description, DueDate, IsCompleted FROM dbo.Tasks WHERE Id = @Id;";
        await using var conn = new SqlConnection(_connectionString);
        return await conn.QueryFirstOrDefaultAsync<TaskModel>(sql, new { Id = id });
    }

    public async Task<bool> UpdateAsync(TaskModel task)
    {
        const string sql = @"
            UPDATE dbo.Tasks
            SET Title = @Title, Description = @Description, DueDate = @DueDate, IsCompleted = @IsCompleted
            WHERE Id = @Id;";

        await using var conn = new SqlConnection(_connectionString);
        return await conn.ExecuteAsync(sql, task) > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = "DELETE FROM dbo.Tasks WHERE Id = @Id;";
        await using var conn = new SqlConnection(_connectionString);
        return await conn.ExecuteAsync(sql, new { Id = id }) > 0;
    }
}