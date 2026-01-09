using Dapper;
using MySql.Data.MySqlClient;

namespace SafeVault.Services
{
    public class UserRepository
    {
        private readonly string _connectionString;

        public UserRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task InsertUserAsync(string username, string email)
        {
            const string sql = """
                INSERT INTO Users (Username, Email)
                VALUES (@Username, @Email);
            """;

            using var connection = new MySqlConnection(_connectionString);
            await connection.ExecuteAsync(sql, new { Username = username, Email = email });
        }
    }
}
