namespace TaskCSharp.Core.Boot;

/// <summary>
/// Boot paths shared by console and API.
/// Mirrors Java: core.boot.BootPathsEnum
/// </summary>
public static class BootPathsEnum
{
    public const string PATH_MIGRATIONS = "database/migrations";

    public static string GetPathLogs() =>
        Environment.GetEnvironmentVariable("APP_LOG_PATH") ?? "storage/logs";

    public static string GetPathMigrations()
    {
        var besideConsole = Path.Combine(AppContext.BaseDirectory, "database", "migrations");
        if (Directory.Exists(besideConsole)) return besideConsole;

        var currentDirectory = Path.Combine(Directory.GetCurrentDirectory(), "database", "migrations");
        if (Directory.Exists(currentDirectory)) return currentDirectory;

        return besideConsole;
    }
}
