using System.Net;
using System.Text;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using TaskCSharp.Modules.Shared.Domain.Enums;
using TaskCSharp.Modules.Shared.Infrastructure.Components.HttpRequester;
using TaskCSharp.Modules.Shared.Infrastructure.Components.Json;
using TaskCSharp.Modules.Shared.Infrastructure.Traits;
using TaskCSharp.Modules.Users.Application.LogInUser;
using TaskCSharp.Modules.Users.Domain.Enums;
using TaskCSharp.Modules.Users.Domain.Exceptions;

namespace TaskCSharp.Modules.Users.Infrastructure.Controllers;

/// <summary>
/// LogInUser REST controller (POST /api/v1/log-in).
/// Mirrors Java: modules.users.infrastructure.controllers.LogInUserRestController
/// </summary>
public sealed class LogInUserRestController
{
    private readonly LogInUserService _service;
    private readonly ILogger<LogInUserRestController> _logger;

    public LogInUserRestController(LogInUserService service, ILogger<LogInUserRestController> logger)
    {
        _service = service;
        _logger = logger;
    }

    public (int StatusCode, IDictionary<string, object?> Body) Invoke()
    {
        try
        {
            var httpRequest = HttpRequester.GetInstance();
            var logInUserDto = LogInUserDto.FromPrimitives(new Dictionary<string, object?>
            {
                [UsersKeyEnum.USER_NAME_INPUT] = httpRequest.GetPostString(UsersKeyEnum.USER_NAME),
                [UsersKeyEnum.PASSWORD] = httpRequest.GetPostString(UsersKeyEnum.PASSWORD)
            });
            return RespondOk(_service.Invoke(logInUserDto).ToPrimitives());
        }
        catch (UsersException.InvalidCredentials exception)
        {
            return RespondDomainError(exception);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "REST login internal error");
            LogTrait.GetInstance().LogException(exception, "LogInUserRestController::Invoke");
            return RespondErrors(
                ExceptionEnum.CODE_INTERNAL_SERVER_ERROR,
                [SharedMessageEnum.AN_UNEXPECTED_ERROR_HAS_OCCURRED]);
        }
    }

    [Function("LogInUserRest")]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "api/v1/log-in")]
        HttpRequestData httpRequestData)
    {
        var body = await new StreamReader(httpRequestData.Body).ReadToEndAsync();
        var post = ParseBody(body);
        var httpRequest = new HttpRequest("POST", "/api/v1/log-in", ReadHeaders(httpRequestData), body, "", new Dictionary<string, object?>(), post);
        var result = HttpRequestContext.GetInstance().RunWithHttpRequest(httpRequest, Invoke);
        return await WriteJsonResponse(httpRequestData, result.StatusCode, result.Body);
    }

    [Function("LogInUserRestOptions")]
    public Task<HttpResponseData> Options(
        [HttpTrigger(AuthorizationLevel.Anonymous, "options", Route = "api/v1/log-in")]
        HttpRequestData req)
    {
        var response = req.CreateResponse(HttpStatusCode.OK);
        response.Headers.Add("Access-Control-Allow-Origin", "*");
        response.Headers.Add("Access-Control-Allow-Methods", "POST, OPTIONS");
        response.Headers.Add("Access-Control-Allow-Headers", "Content-Type");
        response.Headers.Add("Access-Control-Max-Age", "86400");
        return Task.FromResult(response);
    }

    private static (int StatusCode, IDictionary<string, object?> Body) RespondOk(object? data) =>
        (ExceptionEnum.CODE_OK, BuildResponse(ExceptionEnum.CODE_OK, true, [], data));

    private static (int StatusCode, IDictionary<string, object?> Body) RespondDomainError(Exception exception)
    {
        var code = exception is UsersException.InvalidCredentials
            ? ExceptionEnum.CODE_UNAUTHORIZED
            : ExceptionEnum.CODE_BAD_REQUEST;
        return (code, BuildResponse(code, false, [exception.Message], new List<object?>()));
    }

    private static (int StatusCode, IDictionary<string, object?> Body) RespondErrors(int code, List<string> errors) =>
        (code, BuildResponse(code, false, errors, new List<object?>()));

    private static Dictionary<string, object?> BuildResponse(
        int code,
        bool status,
        List<string> errors,
        object? data) => new()
    {
        ["code"] = code,
        ["status"] = status,
        ["errors"] = errors,
        ["data"] = data
    };

    private static Dictionary<string, object?> ParseBody(string body)
    {
        if (string.IsNullOrWhiteSpace(body)) return new Dictionary<string, object?>();
        return JsonSerializer.GetInstance().GetDecoded(body) is IDictionary<string, object?> dictionary
            ? new Dictionary<string, object?>(dictionary)
            : new Dictionary<string, object?>();
    }

    private static Dictionary<string, string> ReadHeaders(HttpRequestData httpRequestData)
    {
        var headers = new Dictionary<string, string>();
        foreach (var header in httpRequestData.Headers)
            headers[header.Key.ToLowerInvariant()] = string.Join(",", header.Value);
        return headers;
    }

    private static async Task<HttpResponseData> WriteJsonResponse(
        HttpRequestData httpRequestData,
        int statusCode,
        object? body)
    {
        var response = httpRequestData.CreateResponse((HttpStatusCode)statusCode);
        response.Headers.Add("Content-Type", "application/json; charset=utf-8");
        response.Headers.Add("Access-Control-Allow-Origin", "*");
        await response.WriteStringAsync(JsonSerializer.GetInstance().GetJson(body), Encoding.UTF8);
        return response;
    }
}
