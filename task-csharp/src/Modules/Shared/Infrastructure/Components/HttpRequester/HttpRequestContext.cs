namespace TaskCSharp.Modules.Shared.Infrastructure.Components.HttpRequester;

/// <summary>
/// Stores the current request per async/thread context (PHP superglobal equivalent).
/// Mirrors Java: modules.shared.infrastructure.components.httprequester.HttpRequestContext
/// </summary>
public sealed class HttpRequestContext
{
    private static readonly AsyncLocal<HttpRequest?> HttpRequestStorage = new();

    public static HttpRequestContext GetInstance() => new();

    public T RunWithHttpRequest<T>(HttpRequest httpRequest, Func<T> callback)
    {
        var previous = HttpRequestStorage.Value;
        HttpRequestStorage.Value = httpRequest;
        try
        {
            return callback();
        }
        finally
        {
            HttpRequestStorage.Value = previous;
        }
    }

    public void LoadHttpRequest(HttpRequest httpRequest) => HttpRequestStorage.Value = httpRequest;

    public HttpRequest GetHttpRequest() => HttpRequestStorage.Value ?? GetEmptyHttpRequest();

    public HttpRequest GetEmptyHttpRequest() => HttpRequest.GetEmpty();
}
