using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using TaskCSharp.Core.Infrastructure.Global;

namespace TaskCSharp.Core.Boot;

/// <summary>
/// Health check endpoint.
/// Mirrors PHP: HealthController
/// </summary>
public sealed class HealthController
{
    private readonly GlobalState _global;
    private readonly ILogger<HealthController> _logger;

    public HealthController(GlobalState global, ILogger<HealthController> logger)
    {
        _global = global;
        _logger = logger;
    }

    [Function("Health")]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "health")]
        HttpRequestData req)
    {
        var response = req.CreateResponse(HttpStatusCode.OK);
        await response.WriteAsJsonAsync(new
        {
            status = "ok",
            runtime = "dotnet",
            version = _global.AppVersion,
            sql_drivers = new[] { "Microsoft.Data.Sqlite" }
        });
        return response;
    }
}