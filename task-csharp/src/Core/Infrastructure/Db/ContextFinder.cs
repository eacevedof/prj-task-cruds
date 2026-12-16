using Microsoft.Extensions.Configuration;

namespace TaskCSharp.Core.Infrastructure.Db;

/// <summary>
/// Finds the database context by APP_ENV.
/// Mirrors PHP: ContextFinder
/// </summary>
public static class ContextFinder
{
    public static ContextDto? GetAuditInstanceByAppEnv()
    {
        var env = Environment.GetEnvironmentVariable("APP_ENV") ?? "local";
        var dbPath = Environment.GetEnvironmentVariable("DB_PATH") ?? "data/task_cruds.sqlite";

        // Ensure directory exists
        var dir = Path.GetDirectoryName(dbPath);
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir);
        }

        return new ContextDto(
            ContextId: $"task-csharp-{env}",
            DbPath: dbPath,
            Environment: env
        );
    }
}