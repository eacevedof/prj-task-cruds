using System.Data;
using System.Text;
using Microsoft.Data.Sqlite;
using TaskCSharp.Core.Infrastructure.Db;
using TaskCSharp.Modules.Shared.Infrastructure.Repositories;

namespace TaskCSharp.Modules.Devops.Infrastructure.Repositories;

public sealed class RunMigrationsWriterSqliteRepository
{
    private readonly IDbConnectionFactory _dbConnectionFactory;

    public RunMigrationsWriterSqliteRepository(IDbConnectionFactory dbConnectionFactory) =>
        _dbConnectionFactory = dbConnectionFactory;

    public void RunSqlFile(string pathSqlFile)
    {
        var sql = GetFileContentSql(pathSqlFile);
        if (string.IsNullOrEmpty(sql)) return;

        using var connection = _dbConnectionFactory.CreateConnection();
        ExecuteRaw(connection, null, sql);
    }

    public void RunMigrationFileAndSave(string pathSqlFile, string migrationFile, int batch)
    {
        using var connection = _dbConnectionFactory.CreateConnection();
        using var transaction = connection.BeginTransaction();
        try
        {
            ExecuteRaw(connection, transaction, GetFileContentSql(pathSqlFile));
            SaveMigration(connection, transaction, migrationFile, batch);
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void MigrateLegacyMigrationsTableIfNeeded()
    {
        using var connection = _dbConnectionFactory.CreateConnection();
        ExecuteNonQuery(connection, null, "ALTER TABLE migrations RENAME TO migrations_legacy");
    }

    public void CopyLegacyMigrationsAndDrop()
    {
        using var connection = _dbConnectionFactory.CreateConnection();
        using var transaction = connection.BeginTransaction();
        try
        {
            ExecuteNonQuery(
                connection,
                transaction,
                @"INSERT OR IGNORE INTO migrations (migration_file, batch)
                  SELECT filename, 1 FROM migrations_legacy");
            ExecuteNonQuery(connection, transaction, "DROP TABLE migrations_legacy");
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public int DeleteMigrationsTableIfExists()
    {
        using var connection = _dbConnectionFactory.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA user_version";
        return Convert.ToInt32(command.ExecuteLoggedScalar() ?? 0);
    }

    private static void SaveMigration(
        IDbConnection connection,
        IDbTransaction transaction,
        string migrationFile,
        int batch)
    {
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = @"
            -- saveMigration
            INSERT INTO migrations (migration_file, batch)
            VALUES (@migrationFile, @batch)";
        command.Parameters.Add(new SqliteParameter("@migrationFile", migrationFile));
        command.Parameters.Add(new SqliteParameter("@batch", batch));
        command.ExecuteLoggedNonQuery();
    }

    private static void ExecuteRaw(IDbConnection connection, IDbTransaction? transaction, string sql)
    {
        foreach (var statement in SplitStatements(sql))
        {
            if (string.IsNullOrWhiteSpace(statement)) continue;
            ExecuteNonQuery(connection, transaction, statement);
        }
    }

    private static void ExecuteNonQuery(IDbConnection connection, IDbTransaction? transaction, string sql)
    {
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = sql;
        command.ExecuteLoggedNonQuery();
    }

    private static string GetFileContentSql(string pathSqlFile) =>
        File.ReadAllText(pathSqlFile, Encoding.UTF8).Trim();

    private static List<string> SplitStatements(string sql)
    {
        var statements = new List<string>();
        var current = new StringBuilder();
        var index = 0;
        while (index < sql.Length)
        {
            var character = sql[index];
            if (character == '-' && index + 1 < sql.Length && sql[index + 1] == '-')
            {
                var lineEnd = sql.IndexOf('\n', index);
                index = lineEnd < 0 ? sql.Length : lineEnd;
                continue;
            }
            if (character == '/' && index + 1 < sql.Length && sql[index + 1] == '*')
            {
                var commentEnd = sql.IndexOf("*/", index + 2, StringComparison.Ordinal);
                index = commentEnd < 0 ? sql.Length : commentEnd + 2;
                continue;
            }
            if (character is '\'' or '"' or '`')
            {
                var literalEnd = sql.IndexOf(character, index + 1);
                if (literalEnd < 0) literalEnd = sql.Length - 1;
                current.Append(sql, index, literalEnd - index + 1);
                index = literalEnd + 1;
                continue;
            }
            if (character == ';')
            {
                AddIfNotBlank(statements, current.ToString());
                current.Clear();
                index++;
                continue;
            }
            current.Append(character);
            index++;
        }
        AddIfNotBlank(statements, current.ToString());
        return statements;
    }

    private static void AddIfNotBlank(List<string> statements, string statement)
    {
        if (!string.IsNullOrWhiteSpace(statement))
            statements.Add(statement.Trim());
    }
}
