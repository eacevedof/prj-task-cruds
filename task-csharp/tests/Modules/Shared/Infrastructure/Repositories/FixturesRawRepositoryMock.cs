using System.Data;
using Microsoft.Data.Sqlite;
using TaskCSharp.Core.Infrastructure.Db;
using TaskCSharp.Modules.Shared.Infrastructure.Components.Password;
using TaskCSharp.Modules.Shared.Infrastructure.Components.Token;
using TaskCSharp.Modules.Shared.Infrastructure.Repositories;

namespace TaskCSharp.Tests.Modules.Shared.Infrastructure.Repositories;

/// <summary>
/// Fresh test DB: real migrations + users/tasks fixtures.
/// Mirrors Java: FixturesRawRepositoryMock
/// </summary>
public sealed class FixturesRawRepositoryMock
{
    private const string NOW = "2026-01-01 00:00:00";
    private readonly IDbConnectionFactory _dbConnectionFactory;

    public FixturesRawRepositoryMock(IDbConnectionFactory dbConnectionFactory) =>
        _dbConnectionFactory = dbConnectionFactory;

    public void InsertFixtures()
    {
        InsertUsers();
        InsertTasks();
    }

    private void InsertUsers()
    {
        var users = new[]
        {
            (UsersRawRepositoryMock.USER_UUID_OK, UsersRawRepositoryMock.USER_NAME_OK, UsersRawRepositoryMock.USER_EMAIL_OK, UsersRawRepositoryMock.USER_API_TOKEN_OK, ""),
            (UsersRawRepositoryMock.USER_UUID_TO_UPDATE, "luis.test", UsersRawRepositoryMock.USER_EMAIL_TO_UPDATE, UsersRawRepositoryMock.USER_API_TOKEN_TO_UPDATE, ""),
            (UsersRawRepositoryMock.USER_UUID_TO_DELETE, "eva.test", UsersRawRepositoryMock.USER_EMAIL_TO_DELETE, UsersRawRepositoryMock.USER_API_TOKEN_TO_DELETE, ""),
            (UsersRawRepositoryMock.USER_UUID_TO_REGENERATE, "rosa.test", UsersRawRepositoryMock.USER_EMAIL_TO_REGENERATE, UsersRawRepositoryMock.USER_API_TOKEN_TO_REGENERATE, ""),
            (UsersRawRepositoryMock.USER_UUID_SEARCH, "sara.test", UsersRawRepositoryMock.USER_EMAIL_SEARCH, UsersRawRepositoryMock.USER_API_TOKEN_SEARCH, ""),
            (UsersRawRepositoryMock.USER_UUID_TO_LOG_IN, UsersRawRepositoryMock.USER_NAME_TO_LOG_IN, UsersRawRepositoryMock.USER_EMAIL_TO_LOG_IN, UsersRawRepositoryMock.USER_API_TOKEN_TO_LOG_IN, UsersRawRepositoryMock.USER_PASSWORD_TO_LOG_IN)
        };
        const string sql = @"
            INSERT INTO users
                (user_uuid, user_name, user_email, password_hash, api_token_hash, created_at, updated_at)
            VALUES
                (@uuid, @name, @email, @passwordHash, @tokenHash, @now, @now)";
        var passwordHasher = PasswordHasher.GetInstance();
        var tokenGenerator = TokenGenerator.GetInstance();
        using var connection = _dbConnectionFactory.CreateConnection();
        foreach (var user in users)
        {
            var passwordHash = user.Item5.Length == 0 ? null : passwordHasher.GetPasswordHash(user.Item5, 12);
            Execute(connection, sql,
                ("@uuid", user.Item1), ("@name", user.Item2), ("@email", user.Item3),
                ("@passwordHash", passwordHash), ("@tokenHash", tokenGenerator.GetTokenHash(user.Item4)),
                ("@now", NOW));
        }
        connection.Close();
    }

    private void InsertTasks()
    {
        var tasks = new[]
        {
            (TasksRawRepositoryMock.TASK_UUID_OK, TasksRawRepositoryMock.TASK_TITLE_OK),
            (TasksRawRepositoryMock.TASK_UUID_TO_UPDATE, "Llamar al banco"),
            (TasksRawRepositoryMock.TASK_UUID_TO_DELETE, "Tirar la basura"),
            (TasksRawRepositoryMock.TASK_UUID_TO_DELETE_GRAPHQL, "Regar las plantas")
        };
        const string sql = @"
            INSERT INTO tasks
                (user_id, task_uuid, task_title, created_at, updated_at)
            VALUES
                ((SELECT id FROM users WHERE user_uuid = @userUuid), @taskUuid, @title, @now, @now)";
        using var connection = _dbConnectionFactory.CreateConnection();
        foreach (var task in tasks)
        {
            Execute(connection, sql,
                ("@userUuid", UsersRawRepositoryMock.USER_UUID_OK),
                ("@taskUuid", task.Item1), ("@title", task.Item2), ("@now", NOW));
        }
        InsertSearchTasks(connection);
        connection.Close();
    }

    private static void InsertSearchTasks(IDbConnection connection)
    {
        var tasks = new[]
        {
            (TasksRawRepositoryMock.SEARCH_TITLE_ALPHA, "pending", "work", TasksRawRepositoryMock.SEARCH_TARGET_DATE_ALPHA, "first"),
            (TasksRawRepositoryMock.SEARCH_TITLE_BETA, "done", "personal", TasksRawRepositoryMock.SEARCH_TARGET_DATE_BETA, "second"),
            (TasksRawRepositoryMock.SEARCH_TITLE_GAMMA, "pending", "other", (string?)null, TasksRawRepositoryMock.SEARCH_DESCRIPTION_GAMMA)
        };
        const string sql = @"
            INSERT INTO tasks
                (user_id, task_uuid, task_title, task_status, task_type, target_date, task_description, created_at, updated_at)
            VALUES
                ((SELECT id FROM users WHERE user_uuid = @userUuid), @taskUuid, @title, @status, @type, @targetDate, @description, @now, @now)";
        for (var i = 0; i < tasks.Length; i++)
        {
            var task = tasks[i];
            Execute(connection, sql,
                ("@userUuid", UsersRawRepositoryMock.USER_UUID_SEARCH),
                ("@taskUuid", $"eeeeeeee-eeee-4eee-8eee-{i:D12}"),
                ("@title", task.Item1), ("@status", task.Item2), ("@type", task.Item3),
                ("@targetDate", task.Item4), ("@description", task.Item5), ("@now", NOW));
        }
    }

    private static void Execute(IDbConnection connection, string sql, params (string Name, object? Value)[] parameters)
    {
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        foreach (var (name, value) in parameters)
            command.Parameters.Add(new SqliteParameter(name, value ?? DBNull.Value));
        command.ExecuteLoggedNonQuery();
    }
}
