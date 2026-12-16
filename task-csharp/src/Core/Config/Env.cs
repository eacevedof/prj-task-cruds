using Microsoft.Extensions.Configuration;

namespace TaskCSharp.Core.Config;

/// <summary>
/// Validates required environment variables at startup.
/// Mirrors PHP: EnvironmentReaderRawRepository::checkRequiredAppEnvVarsOrFail()
/// </summary>
public static class Env
{
    private static readonly string[] RequiredVars =
    [
        "APP_ENV",
        "DB_PATH",
        "JWT_SECRET",
        "JWT_ISSUER",
        "JWT_AUDIENCE",
        "BCRYPT_COST",
        "SENDMAIL_PATH",
        "MAIL_FROM"
    ];

    public static void CheckRequiredAppEnvVarsOrFail()
    {
        var missing = RequiredVars.Where(v => string.IsNullOrEmpty(Environment.GetEnvironmentVariable(v))).ToArray();
        if (missing.Length > 0)
        {
            throw new InvalidOperationException(
                $"Missing required environment variables: {string.Join(", ", missing)}");
        }
    }

    public static string GetOrFail(string key) =>
        Environment.GetEnvironmentVariable(key)
        ?? throw new InvalidOperationException($"Env var '{key}' not set");
}