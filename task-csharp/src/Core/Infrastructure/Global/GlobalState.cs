using Microsoft.Extensions.Configuration;

namespace TaskCSharp.Core.Infrastructure.Global;

/// <summary>
/// Global application state (replaces PHP static globals).
/// Mirrors PHP: Global class / EnvironmentReaderRawRepository
/// </summary>
public sealed class GlobalState
{
    // Published version: when bumping it, add the entry to changelog.md
    public const string APP_VERSION = "3.0.0";
    public const string APP_VERSION_UPDATE = "2026-12-15";

    public string AppVersion => APP_VERSION;
    public string AppVersionUpdate => APP_VERSION_UPDATE;
    public string AppBaseUrl { get; }
    public string JwtSecret { get; }
    public string JwtIssuer { get; }
    public string JwtAudience { get; }
    public int JwtExpiryMinutes { get; }
    public int BcryptCost { get; }
    public string SendmailPath { get; }
    public string MailFrom { get; }
    public string MailSmtpHost { get; }
    public int MailSmtpPort { get; }
    public string MailSmtpUser { get; }
    public string MailSmtpPass { get; }
    public string CorsAllowedOrigins { get; }

    public GlobalState(IConfiguration configuration)
    {
        AppBaseUrl = (configuration["APP_BASE_URL"] ?? "http://localhost:9900").TrimEnd('/');
        JwtSecret = configuration["JWT_SECRET"] ?? throw new InvalidOperationException("JWT_SECRET required");
        JwtIssuer = configuration["JWT_ISSUER"] ?? "task-csharp";
        JwtAudience = configuration["JWT_AUDIENCE"] ?? "task-csharp";
        JwtExpiryMinutes = int.TryParse(configuration["JWT_EXPIRY_MINUTES"], out var exp) ? exp : 60;
        BcryptCost = int.TryParse(configuration["BCRYPT_COST"], out var cost) ? cost : 12;
        SendmailPath = configuration["SENDMAIL_PATH"] ?? "/usr/sbin/sendmail";
        MailFrom = configuration["MAIL_FROM"] ?? "noreply@task-csharp.local";
        MailSmtpHost = configuration["MAIL_SMTP_HOST"] ?? "localhost";
        MailSmtpPort = int.TryParse(configuration["MAIL_SMTP_PORT"], out var port) ? port : 1025;
        MailSmtpUser = configuration["MAIL_SMTP_USER"] ?? "";
        MailSmtpPass = configuration["MAIL_SMTP_PASS"] ?? "";
        CorsAllowedOrigins = configuration["CORS_ALLOWED_ORIGINS"] ?? "http://localhost:9200,http://localhost:9400";
    }
}
