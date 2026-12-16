using System.Collections;
using System.Globalization;
using System.Net;
using System.Text.Json;
using TaskCSharp.Core.Domain.Enums;
using TaskCSharp.Core.Domain.Rules;
using TaskCSharp.Modules.Shared.Infrastructure.Components.Logger;

namespace TaskCSharp.Modules.Shared.Infrastructure.Traits;

/// <summary>
/// App logs in storage/logs/YYYY-MM-DD-&lt;level&gt;.log, with title/context/level per entry.
/// Mirrors Java: modules.shared.infrastructure.traits.LogTrait
/// </summary>
public sealed class LogTrait
{
    private static readonly JsonSerializerOptions PrettyJsonOptions = new()
    {
        WriteIndented = true
    };

    public static LogTrait GetInstance() => new();

    public void LogDebug(object? mixed, string title = "") =>
        WriteLevelLog("debug", "DEBUG", mixed, title);

    public void LogInfo(object? mixed, string title = "") =>
        WriteLevelLog("info", "INFO", mixed, title);

    public void LogSql(string sql, string title = "") =>
        WriteLevelLog("sql", "SQL", sql, title);

    public void LogWarning(object? mixed, string title = "") =>
        WriteLevelLog("warning", "WARNING", mixed, title);

    public void LogError(object? mixed, string title = "") =>
        WriteLevelLog("error", "ERROR", mixed, title);

    public void LogException(Exception throwable, string title)
    {
        var code = throwable is AppException appException ? appException.Code : "0";
        var content = string.Join("\n",
            "ex file:\n\t" + GetExceptionFile(throwable),
            "ex line:\n\t" + GetExceptionLine(throwable),
            "ex code:\n\t" + code,
            "ex message:\n\t" + throwable.Message,
            "ex trace:\n\t" + throwable.StackTrace);
        WriteLevelLog("error", "ERROR", content, title);
    }

    public void LogDebugCli(object? mixed, string title = "")
    {
        var now = DateTime.UtcNow;
        var formattedNow = now.ToString(DateFormatEnum.DATE_TIME, CultureInfo.InvariantCulture);
        var print = GetPrintable(mixed);
        Logger.GetInstance().WriteLog("debug", $"[{formattedNow}][{title}]\n{print}");
        Console.WriteLine(
            $"\u001b[97m[{formattedNow}]\u001b[0m\u001b[93m[{title}]\u001b[0m\n\u001b[92m{print}\u001b[0m");
        Console.Out.Flush();
    }

    private static void WriteLevelLog(string fileName, string level, object? mixed, string title)
    {
        var content = new List<string> { GetRemoteClientIp() };
        if (!string.IsNullOrEmpty(title)) content.Add(title);
        content.Add(GetPrintable(mixed));

        Logger.GetInstance().WriteLog(fileName, $"[{level}] " + string.Join("\n", content));
    }

    private static string GetRemoteClientIp()
    {
        if (IsCli()) return "cli-" + GetServerIp();
        return "unknown";
    }

    private static bool IsCli() =>
        string.IsNullOrEmpty(Environment.GetEnvironmentVariable("FUNCTIONS_WORKER_RUNTIME"));

    private static string GetServerIp()
    {
        try
        {
            return Dns.GetHostEntry(Dns.GetHostName()).AddressList
                .FirstOrDefault(address => address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                ?.ToString() ?? "127.0.0.1";
        }
        catch
        {
            return "127.0.0.1";
        }
    }

    private static string GetPrintable(object? mixed)
    {
        if (mixed is null) return "";
        if (mixed is string text) return text;
        if (mixed is IDictionary || (mixed is IEnumerable && mixed is not string))
            return JsonSerializer.Serialize(mixed, PrettyJsonOptions);
        return Convert.ToString(mixed, CultureInfo.InvariantCulture) ?? "";
    }

    private static string GetExceptionFile(Exception throwable)
    {
        var trace = throwable.StackTrace;
        if (string.IsNullOrEmpty(trace)) return "";
        var line = trace.Split('\n').FirstOrDefault()?.Trim() ?? "";
        return line.StartsWith("at ", StringComparison.Ordinal) ? line[3..] : line;
    }

    private static int GetExceptionLine(Exception throwable)
    {
        var trace = throwable.StackTrace;
        if (string.IsNullOrEmpty(trace)) return 0;
        var match = System.Text.RegularExpressions.Regex.Match(trace, @":line (\d+)");
        return match.Success && int.TryParse(match.Groups[1].Value, out var line) ? line : 0;
    }
}
