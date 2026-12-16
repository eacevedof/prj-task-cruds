using System.Text;
using System.Text.RegularExpressions;
using TaskCSharp.Core.Domain.Enums;

namespace TaskCSharp.Modules.Shared.Infrastructure.Components.Logger;

/// <summary>
/// App logger writing storage/logs/YYYY-MM-DD-&lt;level&gt;.log (or .sql for SQL traces).
/// Mirrors Java: modules.shared.infrastructure.components.logger.Logger
/// </summary>
public sealed class Logger
{
    private static readonly object WriteLock = new();
    private static readonly Regex SqlMarginPattern = new("(?m)^ {8}", RegexOptions.Compiled);

    public static Logger GetInstance() => new();

    public void WriteLog(string filePath, string content, string logsPath = "")
    {
        logsPath = string.IsNullOrEmpty(logsPath)
            ? Environment.GetEnvironmentVariable("APP_LOG_PATH") ?? "storage/logs"
            : logsPath;
        if (string.IsNullOrEmpty(logsPath)) return;

        Directory.CreateDirectory(logsPath);

        var now = DateTime.UtcNow;
        var baseName = Path.GetFileName(filePath);
        var dotIndex = baseName.LastIndexOf('.');
        var name = dotIndex > 0 ? baseName[..dotIndex] : baseName;
        var extension = dotIndex > 0 ? baseName[(dotIndex + 1)..] : "log";
        if (filePath.Contains("sql", StringComparison.OrdinalIgnoreCase)) extension = "sql";

        var finalLogFilePath = Path.Combine(
            Path.GetFullPath(logsPath),
            $"{now.ToString(DateFormatEnum.DATE)}-{name}.{extension}");

        content = content.Trim();
        if (extension == "sql") content = SqlMarginPattern.Replace(content + "\n", "");

        lock (WriteLock)
        {
            var isNewFile = !File.Exists(finalLogFilePath);
            File.AppendAllText(
                finalLogFilePath,
                $"\n[{now.ToString(DateFormatEnum.DATE_TIME)}]\n{content}",
                new UTF8Encoding(false));

            if (isNewFile && !OperatingSystem.IsWindows())
            {
                try
                {
                    File.SetUnixFileMode(
                        finalLogFilePath,
                        UnixFileMode.UserRead | UnixFileMode.UserWrite |
                        UnixFileMode.GroupRead | UnixFileMode.GroupWrite |
                        UnixFileMode.OtherRead | UnixFileMode.OtherWrite);
                }
                catch
                {
                    // best effort, same as PHP chmod
                }
            }
        }
    }
}
