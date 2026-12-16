using TaskCSharp.Core.Domain.Enums;
using Microsoft.Data.Sqlite;
using TaskCSharp.Core.Infrastructure.Db;
using TaskCSharp.Modules.Shared.Infrastructure.Repositories;
using TaskCSharp.Modules.Tasks.Domain.Entities;
using TaskCSharp.Modules.Tasks.Domain.Repositories;

namespace TaskCSharp.Modules.Tasks.Infrastructure.Repositories;

public sealed class TasksWriterSqliteRepository : ITasksWriterSqliteRepository
{
    private readonly IDbConnectionFactory _dbConnectionFactory;

    public TasksWriterSqliteRepository(IDbConnectionFactory dbConnectionFactory) =>
        _dbConnectionFactory = dbConnectionFactory;

    public void Save(TaskEntity task)
    {
        using var conn = _dbConnectionFactory.CreateConnection();
        using var tx = conn.BeginTransaction();
        using var cmd = conn.CreateCommand();
        cmd.Transaction = tx;

        if (task.Id == 0)
        {
            cmd.CommandText = @"
                INSERT INTO tasks (user_id, task_uuid, task_title, task_status, task_type, target_date, task_description, created_at, updated_at)
                VALUES (@userId, @uuid, @title, @status, @type, @target, @desc, @created, @updated);
                SELECT last_insert_rowid();";
        }
        else
        {
            cmd.CommandText = @"
                UPDATE tasks SET
                    task_title = @title,
                    task_status = @status,
                    task_type = @type,
                    target_date = @target,
                    task_description = @desc,
                    updated_at = @updated
                WHERE id = @id";
            cmd.Parameters.Add(new SqliteParameter("@id", task.Id));
        }

        cmd.Parameters.Add(new SqliteParameter("@userId", task.UserId));
        cmd.Parameters.Add(new SqliteParameter("@uuid", task.TaskUuid));
        cmd.Parameters.Add(new SqliteParameter("@title", task.TaskTitle));
        cmd.Parameters.Add(new SqliteParameter("@status", task.TaskStatus));
        cmd.Parameters.Add(new SqliteParameter("@type", task.TaskType));
        cmd.Parameters.Add(new SqliteParameter("@target", string.IsNullOrEmpty(task.TargetDate) ? (object)DBNull.Value : task.TargetDate));
        cmd.Parameters.Add(new SqliteParameter("@desc", string.IsNullOrEmpty(task.TaskDescription) ? (object)DBNull.Value : task.TaskDescription));
        cmd.Parameters.Add(new SqliteParameter("@created", task.CreatedAt.ToString(DateFormatEnum.DATE_TIME)));
        cmd.Parameters.Add(new SqliteParameter("@updated", task.UpdatedAt.ToString(DateFormatEnum.DATE_TIME)));

        if (task.Id == 0)
            task.Id = (long)(cmd.ExecuteLoggedScalar() ?? 0);
        else
            cmd.ExecuteLoggedNonQuery();

        tx.Commit();
    }

    public int Delete(TaskEntity task)
    {
        using var conn = _dbConnectionFactory.CreateConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM tasks WHERE id = @id";
        cmd.Parameters.Add(new SqliteParameter("@id", task.Id));
        return cmd.ExecuteLoggedNonQuery();
    }
}
