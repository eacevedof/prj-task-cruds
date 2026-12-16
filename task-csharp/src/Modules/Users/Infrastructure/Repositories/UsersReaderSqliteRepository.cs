using System.Collections.Generic;
using System.Data;
using Microsoft.Data.Sqlite;
using TaskCSharp.Core.Infrastructure.Db;
using TaskCSharp.Modules.Shared.Infrastructure.Repositories;
using TaskCSharp.Modules.Users.Domain.Entities;
using TaskCSharp.Modules.Users.Domain.Repositories;

namespace TaskCSharp.Modules.Users.Infrastructure.Repositories;

public sealed class UsersReaderSqliteRepository : IUsersReaderSqliteRepository
{
    private readonly IDbConnectionFactory _dbConnectionFactory;

    public UsersReaderSqliteRepository(IDbConnectionFactory dbConnectionFactory) =>
        _dbConnectionFactory = dbConnectionFactory;

    public UserEntity? FindById(long id)
    {
        using var conn = _dbConnectionFactory.CreateConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM users WHERE id = @id";
        cmd.Parameters.Add(new SqliteParameter("@id", id));
        using var reader = cmd.ExecuteLoggedReader();
        return reader.Read() ? Map(reader) : null;
    }

    public UserEntity? FindByUuid(string uuid)
    {
        using var conn = _dbConnectionFactory.CreateConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM users WHERE user_uuid = @uuid";
        cmd.Parameters.Add(new SqliteParameter("@uuid", uuid));
        using var reader = cmd.ExecuteLoggedReader();
        return reader.Read() ? Map(reader) : null;
    }

    public UserEntity? FindByUserName(string userName)
    {
        using var conn = _dbConnectionFactory.CreateConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM users WHERE user_name = @name COLLATE NOCASE";
        cmd.Parameters.Add(new SqliteParameter("@name", userName));
        using var reader = cmd.ExecuteLoggedReader();
        return reader.Read() ? Map(reader) : null;
    }

    public UserEntity? FindByEmail(string email)
    {
        using var conn = _dbConnectionFactory.CreateConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM users WHERE user_email = @email COLLATE NOCASE";
        cmd.Parameters.Add(new SqliteParameter("@email", email));
        using var reader = cmd.ExecuteLoggedReader();
        return reader.Read() ? Map(reader) : null;
    }

    public UserEntity? FindByApiTokenHash(string tokenHash)
    {
        using var conn = _dbConnectionFactory.CreateConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM users WHERE api_token_hash = @hash";
        cmd.Parameters.Add(new SqliteParameter("@hash", tokenHash));
        using var reader = cmd.ExecuteLoggedReader();
        return reader.Read() ? Map(reader) : null;
    }

    public IEnumerable<UserEntity> FindAll(int page, int pageSize)
    {
        var users = new List<UserEntity>();
        using var conn = _dbConnectionFactory.CreateConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM users ORDER BY id LIMIT @limit OFFSET @offset";
        cmd.Parameters.Add(new SqliteParameter("@limit", pageSize));
        cmd.Parameters.Add(new SqliteParameter("@offset", (page - 1) * pageSize));
        using var reader = cmd.ExecuteLoggedReader();
        while (reader.Read()) users.Add(Map(reader));
        return users;
    }

    public long CountAll()
    {
        using var conn = _dbConnectionFactory.CreateConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM users";
        return (long)(cmd.ExecuteLoggedScalar() ?? 0);
    }

    private static UserEntity Map(IDataReader reader) => new()
    {
        Id = reader.GetInt64(reader.GetOrdinal("id")),
        UserUuid = reader.GetString(reader.GetOrdinal("user_uuid")),
        UserName = reader.GetString(reader.GetOrdinal("user_name")),
        UserEmail = reader.GetString(reader.GetOrdinal("user_email")),
        ApiTokenHash = reader.IsDBNull(reader.GetOrdinal("api_token_hash")) ? null : reader.GetString(reader.GetOrdinal("api_token_hash")),
        PasswordHash = reader.IsDBNull(reader.GetOrdinal("password_hash")) ? null : reader.GetString(reader.GetOrdinal("password_hash")),
        CreatedAt = DateTime.Parse(reader.GetString(reader.GetOrdinal("created_at"))),
        UpdatedAt = DateTime.Parse(reader.GetString(reader.GetOrdinal("updated_at")))
    };
}
