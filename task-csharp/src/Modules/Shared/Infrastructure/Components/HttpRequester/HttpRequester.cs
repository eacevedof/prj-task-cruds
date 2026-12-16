using System.Collections.Generic;
using System.Text.RegularExpressions;
using TaskCSharp.Modules.Shared.Application;
using TaskCSharp.Modules.Shared.Domain.Enums;
using TaskCSharp.Modules.Shared.Infrastructure.Components.UserAgent;

namespace TaskCSharp.Modules.Shared.Infrastructure.Components.HttpRequester;

/// <summary>
/// Single point to read the current HTTP request and build request metadata.
/// Mirrors Java: modules.shared.infrastructure.components.httprequester.HttpRequester
/// </summary>
public sealed class HttpRequester
{
    private const int USER_AGENT_MAX_LENGTH = 500;
    private static readonly Regex BearerPattern = new("^Bearer\\s+(\\S+)$", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly HashSet<string> TimeZoneIdentifiers = GetTimeZoneIdentifiers();

    private readonly HttpRequest _httpRequest;

    private HttpRequester()
    {
        _httpRequest = HttpRequestContext.GetInstance().GetHttpRequest();
    }

    public static HttpRequester GetInstance() => new();

    public Dictionary<string, object?> GetPost() => _httpRequest.Post;

    public object? GetPost(string key, object? defaultValue) =>
        Primitives.GetValueOrDefault(_httpRequest.Post, key, defaultValue);

    public string GetPostString(string key) => GetScalarAsString(GetPost(key, ""));

    public Dictionary<string, object?> GetGet() => _httpRequest.Get;

    public object? GetGet(string key, object? defaultValue) =>
        Primitives.GetValueOrDefault(_httpRequest.Get, key, defaultValue);

    public string GetGetString(string key) => GetScalarAsString(GetGet(key, ""));

    public string GetRequestMethod() =>
        (string.IsNullOrEmpty(_httpRequest.Method) ? "get" : _httpRequest.Method).Trim().ToLowerInvariant();

    public string GetRequestUri() =>
        string.IsNullOrEmpty(_httpRequest.RequestUri) ? "/" : _httpRequest.RequestUri;

    public string GetHeaderValueByKey(string key) =>
        _httpRequest.Headers.TryGetValue(key.ToLowerInvariant(), out var value) ? value.Trim() : "";

    public string GetBearerToken()
    {
        var match = BearerPattern.Match(GetHeaderValueByKey("Authorization"));
        return match.Success ? match.Groups[1].Value : "";
    }

    public Dictionary<string, object?> GetMetadata()
    {
        var userAgent = GetUserAgent();
        var userAgentParser = UserAgentParser.GetInstance();
        return Primitives.Of(
            "userIpAddress", GetClientIp(),
            "userBrowser", userAgentParser.GetBrowserName(userAgent),
            "userBrowserVersion", userAgentParser.GetBrowserVersion(userAgent),
            "userOs", userAgentParser.GetOsName(userAgent),
            "userTimeZone", GetTimeZone(),
            "userLanguageCode", GetLanguageCode());
    }

    public string GetUserAgent()
    {
        var userAgent = GetHeaderValueByKey("User-Agent");
        return userAgent.Length <= USER_AGENT_MAX_LENGTH
            ? userAgent
            : userAgent[..USER_AGENT_MAX_LENGTH];
    }

    public string GetClientIp()
    {
        var clientIp = GetHeaderValueByKey("Client-Ip");
        if (!string.IsNullOrEmpty(clientIp)) return clientIp;

        var forwardedForIp = GetHeaderValueByKey("X-Forwarded-For").Split(',')[0].Trim();
        if (!string.IsNullOrEmpty(forwardedForIp)) return forwardedForIp;

        if (!string.IsNullOrEmpty(_httpRequest.RemoteAddr)) return _httpRequest.RemoteAddr;
        return "127.0.0.1";
    }

    public string GetTimeZone()
    {
        var timeZone = GetHeaderValueByKey("X-Time-Zone");
        return TimeZoneIdentifiers.Contains(timeZone) ? timeZone : "";
    }

    public string GetLanguageCode()
    {
        var acceptLanguage = GetHeaderValueByKey("Accept-Language");
        var firstLanguage = acceptLanguage.Split(',')[0].Trim();
        var languageCode = firstLanguage[..Math.Min(2, firstLanguage.Length)].ToLowerInvariant();
        return LanguageCodeEnum.VALUES.Contains(languageCode) ? languageCode : LanguageCodeEnum.EN;
    }

    private static string GetScalarAsString(object? value)
    {
        if (value is string or bool) return Primitives.GetTrimmedString(value);
        if (value is byte or sbyte or short or ushort or int or uint or long or ulong or float or double or decimal)
            return Primitives.GetTrimmedString(value);
        return "";
    }

    private static HashSet<string> GetTimeZoneIdentifiers()
    {
        var identifiers = new HashSet<string>(TimeZoneInfo.GetSystemTimeZones().Select(zone => zone.Id));
        identifiers.Add("UTC");
        return identifiers;
    }
}
