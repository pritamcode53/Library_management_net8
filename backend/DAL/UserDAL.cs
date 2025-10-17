using System.Data;
using Npgsql;
using Dapper;
using backend.Models;

namespace backend.DAL
{
    public class UserDAL
    {
        private readonly string _connectionString;

        public UserDAL(string connectionString)
        {
            _connectionString = connectionString;
        }

        private IDbConnection CreateConnection() => new NpgsqlConnection(_connectionString);

        // Get user by email
        public async Task<User?> GetUserByEmailAsync(string email)
        {
            const string sql = "SELECT * FROM users WHERE email = @Email"; // lowercase table & columns
            using var connection = CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<User>(sql, new { Email = email });
        }

        // Get user by Id
        public async Task<User?> GetUserByIdAsync(int id)
        {
            const string sql = "SELECT * FROM users WHERE id = @Id"; // lowercase table & columns
            using var connection = CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<User>(sql, new { Id = id });
        }

        // Add a new user
        public async Task<User> AddUserAsync(User user)
        {
            const string sql = @"
                INSERT INTO users (name, email, passwordhash) 
                VALUES (@Name, @Email, @PasswordHash)
                RETURNING id;";

            using var connection = CreateConnection();
            var id = await connection.ExecuteScalarAsync<int>(sql, user);
            user.Id = id;
            return user;
        }
    }
}
