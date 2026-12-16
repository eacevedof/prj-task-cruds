using System.Collections.Generic;
using TaskCSharp.Modules.Shared.Infrastructure.Components.HttpRequester;
using TaskCSharp.Modules.Shared.Infrastructure.Components.Json;

namespace TaskCSharp.Tests.Modules.Shared.Infrastructure.Components;

/// <summary>
/// Simulated request loaded into HttpRequestContext, like PHP superglobals.
/// Mirrors Java: HttpRequestMock
/// </summary>
public sealed class HttpRequestMock
{
    private string _bearerToken = "";
    private string _ipAddress = "";
    private Dictionary<string, string> _headers = new();
    private Dictionary<string, string> _routeParams = new();
    private Dictionary<string, object?> _query = new();
    private Dictionary<string, object?> _postRaw = new();

    public static HttpRequestMock GetInstance() => new();

    public HttpRequestMock SetBearerToken(string bearerToken)
    {
        _bearerToken = bearerToken;
        return this;
    }

    public HttpRequestMock SetIpAddress(string ipAddress)
    {
        _ipAddress = ipAddress;
        return this;
    }

    public HttpRequestMock SetHeaders(Dictionary<string, string> headers)
    {
        _headers = headers;
        return this;
    }

    public HttpRequestMock SetRouteParams(Dictionary<string, string> routeParams)
    {
        _routeParams = routeParams;
        return this;
    }

    public HttpRequestMock SetGetParams(Dictionary<string, object?> queryParams)
    {
        _query = queryParams;
        return this;
    }

    public HttpRequestMock SetPostRawParams(Dictionary<string, object?> postParams)
    {
        _postRaw = postParams;
        return this;
    }

    public Dictionary<string, string> GetMockedInstance()
    {
        var requestHeaders = new Dictionary<string, string>
        {
            ["content-type"] = "application/json"
        };
        if (_bearerToken.Length > 0)
            requestHeaders["authorization"] = "Bearer " + _bearerToken;
        foreach (var (headerName, headerValue) in _headers)
            requestHeaders[headerName.ToLowerInvariant()] = headerValue;

        HttpRequestContext.GetInstance().LoadHttpRequest(new HttpRequest(
            "POST",
            "/",
            requestHeaders,
            JsonSerializer.GetInstance().GetJson(_postRaw),
            _ipAddress,
            new Dictionary<string, object?>(_query),
            new Dictionary<string, object?>(_postRaw)));
        return _routeParams;
    }

    public void ResetAll()
    {
        _bearerToken = "";
        _ipAddress = "";
        _headers = new();
        _routeParams = new();
        _query = new();
        _postRaw = new();
    }
}
