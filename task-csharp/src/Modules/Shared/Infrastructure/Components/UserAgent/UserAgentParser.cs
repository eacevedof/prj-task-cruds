using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace TaskCSharp.Modules.Shared.Infrastructure.Components.UserAgent;

/// <summary>
/// Detects browser, version and OS from User-Agent without vendor libraries.
/// Mirrors Java: modules.shared.infrastructure.components.useragent.UserAgentParser
/// </summary>
public sealed class UserAgentParser
{
    private static readonly (string Name, Regex Pattern)[] BrowserPatterns =
    [
        ("Edge", new Regex("Edg(?:e|A|iOS)?/([\\d.]+)")),
        ("Opera", new Regex("(?:OPR|Opera)/([\\d.]+)")),
        ("Firefox", new Regex("(?:Firefox|FxiOS)/([\\d.]+)")),
        ("Chrome", new Regex("(?:Chrome|CriOS)/([\\d.]+)")),
        ("Safari", new Regex("Version/([\\d.]+).*Safari/")),
        ("Postman", new Regex("PostmanRuntime/([\\d.]+)")),
        ("curl", new Regex("^curl/([\\d.]+)"))
    ];

    private static readonly (string Name, Regex Pattern)[] OsPatterns =
    [
        ("Android", new Regex("Android")),
        ("iOS", new Regex("iPhone|iPad|iPod")),
        ("Windows", new Regex("Windows")),
        ("Mac", new Regex("Macintosh|Mac OS X")),
        ("Ubuntu", new Regex("Ubuntu")),
        ("Linux", new Regex("Linux"))
    ];

    public static UserAgentParser GetInstance() => new();

    public string GetBrowserName(string userAgent)
    {
        foreach (var (name, pattern) in BrowserPatterns)
        {
            if (pattern.IsMatch(userAgent)) return name;
        }
        return "";
    }

    public string GetBrowserVersion(string userAgent)
    {
        foreach (var (_, pattern) in BrowserPatterns)
        {
            var match = pattern.Match(userAgent);
            if (match.Success) return match.Groups[1].Value;
        }
        return "";
    }

    public string GetOsName(string userAgent)
    {
        foreach (var (name, pattern) in OsPatterns)
        {
            if (pattern.IsMatch(userAgent)) return name;
        }
        return "";
    }
}
