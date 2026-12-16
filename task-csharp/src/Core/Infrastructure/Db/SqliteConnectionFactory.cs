using System.Data;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;

namespace TaskCSharp.Core.Infrastructure.Db;

/// <summary>
/// SQLite connection factory with busy_timeout and WAL mode.
/// Mirrors PHP: PdoFactory / DbFactory
/// </summary>
public sealed class SqliteConnectionFactory : IDbConnectionFactory
{
    private readonly string _defaultDbPath;
    private readonly int _busyTimeoutMs = 5000;

    public SqliteConnectionFactory(IConfiguration configuration)
    {
        _defaultDbPath = configuration["DB_PATH"] ?? "data/task_cruds.sqlite";
    }

    public IDbConnection CreateConnection() => CreateConnection(_defaultDbPath);

    public IDbConnection CreateConnection(string dbPath)
    {
        var connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = dbPath,
            Mode = SqliteOpenMode.ReadWriteCreate,
            Cache = SqliteCacheMode.Shared,
            ForeignKeys = true
        }.ToString();

        var connection = new SqliteConnection(connectionString);
        connection.Open();

        // Enable WAL mode and busy timeout (matching PHP PDO settings)
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "PRAGMA journal_mode = WAL; PRAGMA busy_timeout = 5000; PRAGMA foreign_keys = ON;";
        cmd.ExecuteNonQuery();

        return connection;
    }
}