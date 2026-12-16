using TaskCSharp.Core.Domain.Enums;
using Microsoft.Data.Sqlite;
using TaskCSharp.Core.Infrastructure.Db;
using TaskCSharp.Modules.Shared.Infrastructure.Repositories;
using TaskCSharp.Modules.Users.Domain.Entities;
using TaskCSharp.Modules.Users.Domain.Repositories;

namespace TaskCSharp.Modules.Users.Infrastructure.Repositories;

public sealed class UsersWriterSqliteRepository : IUsersWriterSqliteRepository
{
    private readonly IDbConnectionFactory _dbConnectionFactory;

    public UsersWriterSqliteRepository(IDbConnectionFactory dbConnectionFactory) =>
        _dbConnectionFactory = dbConnectionFactory;

    public void Save(UserEntity user)
    {
        using var conn = _dbConnectionFactory.CreateConnection();
        using var tx = conn.BeginTransaction();
        using var cmd = conn.CreateCommand();
        cmd.Transaction = tx;

        if (user.Id == 0)
        {
            cmd.CommandText = @"
                INSERT INTO users (user_uuid, user_name, user_email, api_token_hash, password_hash, created_at, updated_at)
                VALUES (@uuid, @name, @email, @token, @pass, @created, @updated);
                SELECT last_insert_rowid();";
        }
        else
        {
            cmd.CommandText = @"
                UPDATE users SET
                    user_name = @name,
                    user_email = @email,
                    api_token_hash = @token,
                    password_hash = @pass,
                    updated_at = @updated
                WHERE id = @id";
            cmd.Parameters.Add(new SqliteParameter("@id", user.Id));
        }

        cmd.Parameters.Add(new SqliteParameter("@uuid", user.UserUuid));
        cmd.Parameters.Add(new SqliteParameter("@name", user.UserName));
        cmd.Parameters.Add(new SqliteParameter("@email", user.UserEmail));
        cmd.Parameters.Add(new SqliteParameter("@token", user.ApiTokenHash ?? (object)DBNull.Value));
        cmd.Parameters.Add(new SqliteParameter("@pass", user.PasswordHash ?? (object)DBNull.Value));
        cmd.Parameters.Add(new SqliteParameter("@created", user.CreatedAt.ToString(DateFormatEnum.DATE_TIME)));
        cmd.Parameters.Add(new SqliteParameter("@updated", user.UpdatedAt.ToString(DateFormatEnum.DATE_TIME)));

        if (user.Id == 0)
            user.Id = (long)(cmd.ExecuteLoggedScalar() ?? 0);
        else
            cmd.ExecuteLoggedNonQuery();

        tx.Commit();
    }

    public int Delete(UserEntity user)
    {
        using var conn = _dbConnectionFactory.CreateConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM users WHERE id = @id";
        cmd.Parameters.Add(new SqliteParameter("@id", user.Id));
        return cmd.ExecuteLoggedNonQuery();
    }
}
