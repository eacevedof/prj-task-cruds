using System.Collections.Generic;
using TaskCSharp.Modules.Shared.Application;
using TaskCSharp.Modules.Shared.Domain.Enums;
using TaskCSharp.Tests.Modules.Shared.Infrastructure.Components;

namespace TaskCSharp.Tests.Modules.Shared.Infrastructure.Components.Http.HttpRequest.Mothers;

public sealed class RequestMetadataRequestMother
{
    private const string IP_ADDRESS = "203.0.113.7";
    private const string UA_CHROME_WINDOWS = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/141.0.0.0 Safari/537.36";
    private const string UA_SAFARI_IPHONE = "Mozilla/5.0 (iPhone; CPU iPhone OS 18_5 like Mac OS X) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/18.5 Mobile/15E148 Safari/604.1";
    private const string UA_EDGE_WINDOWS = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/141.0.0.0 Safari/537.36 Edg/141.0.3537.57";
    private const string UA_CHROME_ANDROID = "Mozilla/5.0 (Linux; Android 15; Pixel 9) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/141.0.0.0 Mobile Safari/537.36";
    private const string UA_CURL = "curl/8.10.1";
    private const string UA_FIREFOX_LINUX = "Mozilla/5.0 (X11; Linux x86_64; rv:144.0) Gecko/20100101 Firefox/144.0";

    public static RequestMetadataRequestMother GetInstance() => new();

    public void LoadRequestByTestCase(string useCase)
    {
        var httpRequestMock = HttpRequestMock.GetInstance().SetIpAddress(IP_ADDRESS);
        switch (useCase)
        {
            case RequestMetadataTestCaseEnum.OK_AS_CHROME_ON_WINDOWS_IN_SPANISH:
                httpRequestMock.SetHeaders(GetHeaders(
                    "User-Agent", UA_CHROME_WINDOWS,
                    "Accept-Language", "es-ES,es;q=0.9,en;q=0.8",
                    "X-Time-Zone", "Europe/Madrid"));
                break;
            case RequestMetadataTestCaseEnum.OK_AS_SAFARI_ON_IPHONE_IN_ENGLISH:
                httpRequestMock.SetHeaders(GetHeaders(
                    "User-Agent", UA_SAFARI_IPHONE,
                    "Accept-Language", "en-US,en;q=0.9",
                    "X-Time-Zone", "America/New_York"));
                break;
            case RequestMetadataTestCaseEnum.OK_AS_EDGE_NOT_CHROME_ON_WINDOWS:
                httpRequestMock.SetHeaders(GetHeaders("User-Agent", UA_EDGE_WINDOWS));
                break;
            case RequestMetadataTestCaseEnum.OK_AS_ANDROID_NOT_LINUX:
                httpRequestMock.SetHeaders(GetHeaders("User-Agent", UA_CHROME_ANDROID));
                break;
            case RequestMetadataTestCaseEnum.OK_AS_DEFAULTS_BY_CURL_WITHOUT_HEADERS:
                httpRequestMock.SetHeaders(GetHeaders("User-Agent", UA_CURL));
                break;
            case RequestMetadataTestCaseEnum.OK_AS_DEFAULTS_BY_UNSUPPORTED_LANGUAGE_AND_INVALID_TIME_ZONE:
                httpRequestMock.SetHeaders(GetHeaders(
                    "User-Agent", UA_FIREFOX_LINUX,
                    "Accept-Language", "fr-FR,fr;q=0.9",
                    "X-Time-Zone", "Mars/Olympus_Mons"));
                break;
            default:
                throw new ArgumentException("unknown test case " + useCase);
        }
        httpRequestMock.GetMockedInstance();
    }

    public Dictionary<string, object?> GetExpectedMetadataByTestCase(string useCase) => useCase switch
    {
        RequestMetadataTestCaseEnum.OK_AS_CHROME_ON_WINDOWS_IN_SPANISH =>
            GetMetadata("Chrome", "141.0.0.0", "Windows", "Europe/Madrid", LanguageCodeEnum.ES),
        RequestMetadataTestCaseEnum.OK_AS_SAFARI_ON_IPHONE_IN_ENGLISH =>
            GetMetadata("Safari", "18.5", "iOS", "America/New_York", LanguageCodeEnum.EN),
        RequestMetadataTestCaseEnum.OK_AS_EDGE_NOT_CHROME_ON_WINDOWS =>
            GetMetadata("Edge", "141.0.3537.57", "Windows", "", LanguageCodeEnum.EN),
        RequestMetadataTestCaseEnum.OK_AS_ANDROID_NOT_LINUX =>
            GetMetadata("Chrome", "141.0.0.0", "Android", "", LanguageCodeEnum.EN),
        RequestMetadataTestCaseEnum.OK_AS_DEFAULTS_BY_CURL_WITHOUT_HEADERS =>
            GetMetadata("curl", "8.10.1", "", "", LanguageCodeEnum.EN),
        RequestMetadataTestCaseEnum.OK_AS_DEFAULTS_BY_UNSUPPORTED_LANGUAGE_AND_INVALID_TIME_ZONE =>
            GetMetadata("Firefox", "144.0", "Linux", "", LanguageCodeEnum.EN),
        _ => throw new ArgumentException("unknown test case " + useCase)
    };

    private static Dictionary<string, object?> GetMetadata(
        string userBrowser,
        string userBrowserVersion,
        string userOs,
        string userTimeZone,
        string userLanguageCode) => Primitives.Of(
            "userIpAddress", IP_ADDRESS,
            "userBrowser", userBrowser,
            "userBrowserVersion", userBrowserVersion,
            "userOs", userOs,
            "userTimeZone", userTimeZone,
            "userLanguageCode", userLanguageCode);

    private static Dictionary<string, string> GetHeaders(params string[] namesAndValues)
    {
        var headers = new Dictionary<string, string>();
        for (var i = 0; i + 1 < namesAndValues.Length; i += 2)
            headers[namesAndValues[i]] = namesAndValues[i + 1];
        return headers;
    }
}
