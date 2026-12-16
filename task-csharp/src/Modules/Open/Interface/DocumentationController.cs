using System.Net;
using System.Text;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using TaskCSharp.Modules.Open.Infrastructure.Documentation;

namespace TaskCSharp.Modules.Open.Interface;

/// <summary>
/// Documentation endpoints (HTML rendered from markdown, like PHP/Rust).
/// </summary>
public sealed class DocumentationController
{
    private readonly DocumentationService _service;
    private readonly ILogger<DocumentationController> _logger;

    public DocumentationController(DocumentationService service, ILogger<DocumentationController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [Function("DocumentationIndex")]
    public async Task<HttpResponseData> Index(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "api/v1")]
        HttpRequestData req) => await WriteHtml(req, _service.GetDocumentation());

    [Function("DocumentationChangelog")]
    public async Task<HttpResponseData> Changelog(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "api/v1/changelog")]
        HttpRequestData req) => await WriteHtml(req, _service.GetChangelog());

    [Function("DocumentationCss")]
    public async Task<HttpResponseData> Css(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "assets/Modules/Documentation/Css/documentation.css")]
        HttpRequestData req) => await WriteAsset(req, _service.GetDocumentationCss(), "text/css");

    [Function("DocumentationJs")]
    public async Task<HttpResponseData> Js(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "assets/Modules/Documentation/Js/documentation.js")]
        HttpRequestData req) => await WriteAsset(req, _service.GetDocumentationJs(), "text/javascript");

    private static async Task<HttpResponseData> WriteHtml(HttpRequestData req, string html) =>
        await WriteAsset(req, html, "text/html");

    private static async Task<HttpResponseData> WriteAsset(HttpRequestData req, string content, string contentType)
    {
        var response = req.CreateResponse(HttpStatusCode.OK);
        response.Headers.Add("Content-Type", $"{contentType}; charset=utf-8");
        await response.WriteStringAsync(content, Encoding.UTF8);
        return response;
    }
}
