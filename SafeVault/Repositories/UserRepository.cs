
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using SafeVault.Models;

namespace SafeVault.Repositories;

public class UserRepository : IUserRepository
{
    private readonly string _connectionString;

    public UserRepository(IConfiguration configuration)
    {
        _connectionString =
            configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Database connection string is missing.");
    }

    public async Task<User?> GetUserByUsernameAsync(
        string username,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT Id, Username, Email, PasswordHash, Role
            FROM dbo.Users
            WHERE Username = @Username;
            """;

        await using var connection =
            new SqlConnection(_connectionString);

        await using var command =
            new SqlCommand(sql, connection);

        command.Parameters.Add(
            "@Username",
            SqlDbType.NVarChar,
            100).Value = username;

        await connection.OpenAsync(cancellationToken);

        await using var reader =
            await command.ExecuteReaderAsync(cancellationToken);

        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        return new User
        {
            Id = reader.GetInt32(reader.GetOrdinal("Id")),
            Username = reader.GetString(reader.GetOrdinal("Username")),
            Email = reader.GetString(reader.GetOrdinal("Email")),
            PasswordHash = reader.GetString(
                reader.GetOrdinal("PasswordHash")),
            Role = reader.GetString(reader.GetOrdinal("Role"))
        };
    }


    public async Task CreateUserAsync(
        User user,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
        INSERT INTO dbo.Users
            (Username, Email, PasswordHash)
        VALUES
            (@Username, @Email, @PasswordHash);
        """;

        await using var connection =
            new SqlConnection(_connectionString);

        await using var command =
            new SqlCommand(sql, connection);

        command.Parameters.Add(
            "@Username", SqlDbType.NVarChar, 100).Value = user.Username;

        command.Parameters.Add(
            "@Email", SqlDbType.NVarChar, 256).Value = user.Email;

        command.Parameters.Add(
            "@PasswordHash", SqlDbType.NVarChar, 500).Value = user.PasswordHash;

        await connection.OpenAsync(cancellationToken);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

}
