using System.Collections.Generic;
using System.Data;
using Microsoft.Data.Sqlite;
using TaskCSharp.Core.Infrastructure.Db;
using TaskCSharp.Modules.Shared.Infrastructure.Repositories;
using TaskCSharp.Modules.Tasks.Domain.Entities;
using TaskCSharp.Modules.Tasks.Domain.Repositories;

namespace TaskCSharp.Modules.Tasks.Infrastructure.Repositories;

public sealed class TasksReaderSqliteRepository : ITasksReaderSqliteRepository
{
    private const string BaseSelect = "SELECT t.*, u.user_uuid AS user_uuid FROM tasks t JOIN users u ON u.id = t.user_id";

    private readonly IDbConnectionFactory _dbConnectionFactory;

    public TasksReaderSqliteRepository(IDbConnectionFactory dbConnectionFactory) =>
        _dbConnectionFactory = dbConnectionFactory;

    public TaskEntity? FindById(long id)
    {
        using var conn = _dbConnectionFactory.CreateConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = $"{BaseSelect} WHERE t.id = @id";
        cmd.Parameters.Add(new SqliteParameter("@id", id));
        using var reader = cmd.ExecuteLoggedReader();
        return reader.Read() ? Map(reader) : null;
    }

    public TaskEntity? FindByUuid(string uuid)
    {
        using var conn = _dbConnectionFactory.CreateConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = $"{BaseSelect} WHERE t.task_uuid = @uuid";
        cmd.Parameters.Add(new SqliteParameter("@uuid", uuid));
        using var reader = cmd.ExecuteLoggedReader();
        return reader.Read() ? Map(reader) : null;
    }

    public TaskEntity? FindByUuidAndUserId(string uuid, long userId)
    {
        using var conn = _dbConnectionFactory.CreateConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = $"{BaseSelect} WHERE t.task_uuid = @uuid AND t.user_id = @userId";
        cmd.Parameters.Add(new SqliteParameter("@uuid", uuid));
        cmd.Parameters.Add(new SqliteParameter("@userId", userId));
        using var reader = cmd.ExecuteLoggedReader();
        return reader.Read() ? Map(reader) : null;
    }

    public IEnumerable<TaskEntity> FindByUserId(long userId, int page, int pageSize, string? status, string? type)
        => FindByUserIdFiltered(userId, null, status, type, null, null, pageSize, (page - 1) * pageSize);

    public long CountByUserId(long userId, string? status, string? type)
        => CountByUserIdFiltered(userId, null, status, type, null, null);

    public IEnumerable<TaskEntity> FindByUserIdFiltered(long userId, string? taskText, string? status, string? type, string? targetDateFrom, string? targetDateTo, int limit, int offset)
    {
        var tasks = new List<TaskEntity>();
        using var conn = _dbConnectionFactory.CreateConnection();
        using var cmd = conn.CreateCommand();

        var sql = BaseSelect + " WHERE t.user_id = @userId";
        var parameters = new List<SqliteParameter> { new("@userId", userId) };
        AppendFilters(ref sql, parameters, taskText, status, type, targetDateFrom, targetDateTo);

        sql += " ORDER BY t.id DESC LIMIT @limit OFFSET @offset";
        parameters.Add(new("@limit", limit));
        parameters.Add(new("@offset", offset));

        cmd.CommandText = sql;
        foreach (var parameter in parameters) cmd.Parameters.Add(parameter);

        using var reader = cmd.ExecuteLoggedReader();
        while (reader.Read()) tasks.Add(Map(reader));
        return tasks;
    }

    public long CountByUserIdFiltered(long userId, string? taskText, string? status, string? type, string? targetDateFrom, string? targetDateTo)
    {
        using var conn = _dbConnectionFactory.CreateConnection();
        using var cmd = conn.CreateCommand();

        var sql = "SELECT COUNT(*) FROM tasks t WHERE t.user_id = @userId";
        var parameters = new List<SqliteParameter> { new("@userId", userId) };
        AppendFilters(ref sql, parameters, taskText, status, type, targetDateFrom, targetDateTo);

        cmd.CommandText = sql;
        foreach (var parameter in parameters) cmd.Parameters.Add(parameter);

        return (long)(cmd.ExecuteLoggedScalar() ?? 0);
    }

    private static void AppendFilters(ref string sql, List<SqliteParameter> parameters, string? taskText, string? status, string? type, string? targetDateFrom, string? targetDateTo)
    {
        if (!string.IsNullOrEmpty(taskText))
        {
            sql += " AND (LOWER(t.task_title) LIKE @text ESCAPE '\\' OR LOWER(COALESCE(t.task_description, '')) LIKE @text ESCAPE '\\')";
            var escaped = taskText.ToLowerInvariant().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
            parameters.Add(new("@text", $"%{escaped}%"));
        }
        if (!string.IsNullOrEmpty(status))
        {
            sql += " AND t.task_status = @status";
            parameters.Add(new("@status", status));
        }
        if (!string.IsNullOrEmpty(type))
        {
            sql += " AND t.task_type = @type";
            parameters.Add(new("@type", type));
        }
        if (!string.IsNullOrEmpty(targetDateFrom))
        {
            sql += " AND t.target_date IS NOT NULL AND t.target_date != '' AND t.target_date >= @targetFrom";
            parameters.Add(new("@targetFrom", targetDateFrom));
        }
        if (!string.IsNullOrEmpty(targetDateTo))
        {
            sql += " AND t.target_date IS NOT NULL AND t.target_date != '' AND t.target_date <= @targetTo";
            parameters.Add(new("@targetTo", targetDateTo));
        }
    }

    public IEnumerable<TaskEntity> FindAll(int page, int pageSize)
    {
        var tasks = new List<TaskEntity>();
        using var conn = _dbConnectionFactory.CreateConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = $"{BaseSelect} ORDER BY t.id LIMIT @limit OFFSET @offset";
        cmd.Parameters.Add(new SqliteParameter("@limit", pageSize));
        cmd.Parameters.Add(new SqliteParameter("@offset", (page - 1) * pageSize));
        using var reader = cmd.ExecuteLoggedReader();
        while (reader.Read()) tasks.Add(Map(reader));
        return tasks;
    }

    public long CountAll()
    {
        using var conn = _dbConnectionFactory.CreateConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM tasks";
        return (long)(cmd.ExecuteLoggedScalar() ?? 0);
    }

    private static TaskEntity Map(IDataReader reader) => new()
    {
        Id = reader.GetInt64(reader.GetOrdinal("id")),
        UserId = reader.GetInt64(reader.GetOrdinal("user_id")),
        UserUuid = reader.GetString(reader.GetOrdinal("user_uuid")),
        TaskUuid = reader.GetString(reader.GetOrdinal("task_uuid")),
        TaskTitle = reader.GetString(reader.GetOrdinal("task_title")),
        TaskStatus = reader.GetString(reader.GetOrdinal("task_status")),
        TaskType = reader.GetString(reader.GetOrdinal("task_type")),
        TargetDate = reader.IsDBNull(reader.GetOrdinal("target_date")) ? null : reader.GetString(reader.GetOrdinal("target_date")),
        TaskDescription = reader.IsDBNull(reader.GetOrdinal("task_description")) ? null : reader.GetString(reader.GetOrdinal("task_description")),
        CreatedAt = DateTime.Parse(reader.GetString(reader.GetOrdinal("created_at"))),
        UpdatedAt = DateTime.Parse(reader.GetString(reader.GetOrdinal("updated_at")))
    };
}
