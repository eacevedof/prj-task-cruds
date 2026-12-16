using System.Collections.Generic;

namespace TaskCSharp.Modules.Shared.Infrastructure.Components.HttpRequester;

public sealed class HttpRequest
{
    public string Method { get; }
    public string RequestUri { get; }
    public Dictionary<string, string> Headers { get; }
    public string Body { get; }
    public string RemoteAddr { get; }
    public Dictionary<string, object?> Get { get; }
    public Dictionary<string, object?> Post { get; set; }

    public HttpRequest(
        string method,
        string requestUri,
        Dictionary<string, string> headers,
        string body,
        string remoteAddr,
        Dictionary<string, object?> get,
        Dictionary<string, object?> post)
    {
        Method = method;
        RequestUri = requestUri;
        Headers = headers;
        Body = body;
        RemoteAddr = remoteAddr;
        Get = get;
        Post = post;
    }

    public static HttpRequest GetEmpty() => new(
        "",
        "",
        new Dictionary<string, string>(),
        "",
        "",
        new Dictionary<string, object?>(),
        new Dictionary<string, object?>());
}
