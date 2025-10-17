using Dapper;
using Npgsql;
using backend.Models;
using System.Data;

namespace backend.DAL
{
    public class BookDAL
    {
        private readonly string _connectionString;

        public BookDAL(string connectionString)
        {
            _connectionString = connectionString;
        }

        private IDbConnection CreateConnection() => new NpgsqlConnection(_connectionString);

        public async Task<Book> AddBookAsync(Book book)
        {
            const string sql = @"
                INSERT INTO Books (Title, Author, PublishedYear, CoverImage, AddedByUserId)
                VALUES (@Title, @Author, @PublishedYear, @CoverImage, @AddedByUserId)
                RETURNING *;";

            using var conn = CreateConnection();
            return await conn.QuerySingleAsync<Book>(sql, book);
        }

        public async Task UpdateBookAsync(Book book)
        {
            const string sql = @"
                UPDATE Books
                SET Title = @Title,
                    Author = @Author,
                    PublishedYear = @PublishedYear,
                    CoverImage = @CoverImage
                WHERE Id = @Id;";

            using var conn = CreateConnection();
            await conn.ExecuteAsync(sql, book);
        }

        public async Task DeleteBookAsync(Book book)
        {
            const string sql = "DELETE FROM Books WHERE Id = @Id;";
            using var conn = CreateConnection();
            await conn.ExecuteAsync(sql, book);
        }

        public async Task<List<Book>> GetAllBooksAsync()
        {
            const string sql = "SELECT * FROM Books;";
            using var conn = CreateConnection();
            var books = await conn.QueryAsync<Book>(sql);
            return books.ToList();
        }

        public async Task<List<Book>> GetBooksByUserAsync(int userId)
        {
            const string sql = "SELECT * FROM Books WHERE AddedByUserId = @userId;";
            using var conn = CreateConnection();
            var books = await conn.QueryAsync<Book>(sql, new { userId });
            return books.ToList();
        }

        public async Task<Book?> SearchBookByName(string name)
        {
            const string sql = "SELECT * FROM Books WHERE Title ILIKE @name LIMIT 1;";
            using var conn = CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<Book>(sql, new { name = $"%{name}%" });
        }
    }
}
