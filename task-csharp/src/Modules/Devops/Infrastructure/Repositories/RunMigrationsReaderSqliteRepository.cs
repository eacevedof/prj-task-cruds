using System.Data;
using Microsoft.Data.Sqlite;
using TaskCSharp.Core.Infrastructure.Db;
using TaskCSharp.Modules.Shared.Infrastructure.Repositories;

namespace TaskCSharp.Modules.Devops.Infrastructure.Repositories;

public sealed class RunMigrationsReaderSqliteRepository
{
    private readonly IDbConnectionFactory _dbConnectionFactory;

    public RunMigrationsReaderSqliteRepository(IDbConnectionFactory dbConnectionFactory) =>
        _dbConnectionFactory = dbConnectionFactory;

    public bool DoesMigrationsTableExist(string tableName)
    {
        using var connection = _dbConnectionFactory.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            -- doesTableExist
            SELECT COUNT(*) AS n_rows
            FROM sqlite_master
            WHERE type = 'table'
            AND name = @name";
        command.Parameters.Add(new SqliteParameter("@name", tableName));
        return Convert.ToInt64(command.ExecuteLoggedScalar() ?? 0L) > 0;
    }

    public bool HasColumn(string tableName, string columnName)
    {
        using var connection = _dbConnectionFactory.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = $"PRAGMA table_info(`{tableName}`)";
        using var reader = command.ExecuteLoggedReader();
        while (reader.Read())
        {
            if (string.Equals(reader.GetString(reader.GetOrdinal("name")), columnName, StringComparison.OrdinalIgnoreCase))
                return true;
        }
        return false;
    }

    public List<string> GetRanMigrationsFiles()
    {
        var migrationFiles = new List<string>();
        using var connection = _dbConnectionFactory.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            -- getRanMigrationsFiles
            SELECT migration_file
            FROM migrations
            ORDER BY migration_file";
        using var reader = command.ExecuteLoggedReader();
        while (reader.Read())
            migrationFiles.Add(reader.GetString(0));
        return migrationFiles;
    }

    public int GetMaxBatch()
    {
        using var connection = _dbConnectionFactory.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            -- getMaxBatch
            SELECT COALESCE(MAX(batch), 0) AS max_batch
            FROM migrations";
        return Convert.ToInt32(command.ExecuteLoggedScalar() ?? 0);
    }
}
