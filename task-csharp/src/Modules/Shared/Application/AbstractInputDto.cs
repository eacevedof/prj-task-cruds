using System.Collections.Generic;
using TaskCSharp.Modules.Shared.Domain.Enums;

namespace TaskCSharp.Modules.Shared.Application;

/// <summary>
/// Request metadata carried by every input DTO (ip, browser, so, time zone, language).
/// Mirrors Java: modules.shared.application.AbstractInputDto
/// </summary>
public abstract class AbstractInputDto
{
    public string UserIpAddress { get; }
    public string UserBrowser { get; }
    public string UserBrowserVersion { get; }
    public string UserOs { get; }
    public string UserTimeZone { get; }
    public string UserLanguageCode { get; }

    protected AbstractInputDto(IDictionary<string, object?> primitives)
    {
        UserIpAddress = Primitives.GetTrimmedString(Get(primitives, "userIpAddress"));
        UserBrowser = Primitives.GetTrimmedString(Get(primitives, "userBrowser"));
        UserBrowserVersion = Primitives.GetTrimmedString(Get(primitives, "userBrowserVersion"));
        UserOs = Primitives.GetTrimmedString(Get(primitives, "userOs"));
        UserTimeZone = Primitives.GetTrimmedString(Get(primitives, "userTimeZone"));
        var languageCode = Primitives.GetTrimmedString(Get(primitives, "userLanguageCode"));
        UserLanguageCode = languageCode.Length == 0 ? LanguageCodeEnum.EN : languageCode;
    }

    private static object? Get(IDictionary<string, object?> primitives, string key) =>
        primitives.TryGetValue(key, out var value) ? value : null;
}
