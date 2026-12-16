using System.Net;
using System.Text;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using TaskCSharp.Modules.GraphQl.Application.ExecuteGraphQlQuery;
using TaskCSharp.Modules.Shared.Application;
using TaskCSharp.Modules.Shared.Domain.Enums;
using TaskCSharp.Modules.Shared.GraphQl;
using TaskCSharp.Modules.Shared.Infrastructure.Components.HttpRequester;
using TaskCSharp.Modules.Shared.Infrastructure.Components.Json;
using TaskCSharp.Modules.Shared.Infrastructure.Traits;
using TaskCSharp.Modules.Users.Application.AuthenticateUser;
using TaskCSharp.Modules.Users.Domain.Exceptions;

namespace TaskCSharp.Modules.GraphQl.Infrastructure.Controllers;

/// <summary>
/// POST /graphql endpoint Function.
/// Mirrors Java/PHP: ExecuteGraphQlQueryController
/// </summary>
public sealed class ExecuteGraphQlQueryController
{
    private readonly ExecuteGraphQlQueryService _executeGraphQlQueryService;
    private readonly AuthenticateUserService _authenticateUserService;
    private readonly ILogger<ExecuteGraphQlQueryController> _logger;

    public ExecuteGraphQlQueryController(
        ExecuteGraphQlQueryService executeGraphQlQueryService,
        AuthenticateUserService authenticateUserService,
        ILogger<ExecuteGraphQlQueryController> logger)
    {
        _executeGraphQlQueryService = executeGraphQlQueryService;
        _authenticateUserService = authenticateUserService;
        _logger = logger;
    }

    public (int StatusCode, IDictionary<string, object?> Body) Invoke()
    {
        var httpRequester = HttpRequester.GetInstance();
        var executeGraphQlRequestDto = ExecuteGraphQlRequestDto.FromPrimitives(httpRequester.GetPost());
        if (executeGraphQlRequestDto.Query.Length == 0)
        {
            return (
                ExceptionEnum.CODE_BAD_REQUEST,
                ExecuteGraphQlResultDto.FromErrorMessage(GraphQlMessageEnum.GRAPHQL_QUERY_IS_REQUIRED).ToPrimitives());
        }

        try
        {
            var executeGraphQlResultDto = _executeGraphQlQueryService.Invoke(
                executeGraphQlRequestDto,
                GetGraphQlRequestContext(httpRequester));
            return (ExceptionEnum.CODE_OK, executeGraphQlResultDto.ToPrimitives());
        }
        catch (Exception exception)
        {
            LogTrait.GetInstance().LogException(exception, "ExecuteGraphQlQueryController::Invoke");
            return (
                ExceptionEnum.CODE_INTERNAL_SERVER_ERROR,
                ExecuteGraphQlResultDto.FromErrorMessage(SharedMessageEnum.AN_UNEXPECTED_ERROR_HAS_OCCURRED).ToPrimitives());
        }
    }

    [Function("ExecuteGraphQlQuery")]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "graphql")]
        HttpRequestData httpRequestData)
    {
        var body = await new StreamReader(httpRequestData.Body).ReadToEndAsync();
        var post = ParseBody(body);
        var httpRequest = new HttpRequest(
            "POST",
            "/graphql",
            ReadHeaders(httpRequestData),
            body,
            "",
            new Dictionary<string, object?>(),
            post);
        var result = HttpRequestContext.GetInstance().RunWithHttpRequest(httpRequest, Invoke);
        return await WriteJsonResponse(httpRequestData, result.StatusCode, result.Body);
    }

    [Function("GraphQlOptions")]
    public Task<HttpResponseData> Options(
        [HttpTrigger(AuthorizationLevel.Anonymous, "options", Route = "graphql")]
        HttpRequestData httpRequestData)
    {
        var response = httpRequestData.CreateResponse(HttpStatusCode.OK);
        response.Headers.Add("Access-Control-Allow-Origin", "*");
        response.Headers.Add("Access-Control-Allow-Methods", "POST, OPTIONS");
        response.Headers.Add("Access-Control-Allow-Headers", "Content-Type, Authorization");
        response.Headers.Add("Access-Control-Max-Age", "86400");
        return Task.FromResult(response);
    }

    private GraphQlRequestContext GetGraphQlRequestContext(HttpRequester httpRequester)
    {
        var graphQlRequestContext = new GraphQlRequestContext();
        var bearerToken = httpRequester.GetBearerToken();
        if (string.IsNullOrEmpty(bearerToken)) return graphQlRequestContext;

        try
        {
            var authenticateUserDto = AuthenticateUserDto.FromPrimitives(Primitives.Merge(
                Primitives.Of("apiToken", bearerToken),
                httpRequester.GetMetadata()));
            var authenticateUserResultDto = _authenticateUserService.Invoke(authenticateUserDto);
            graphQlRequestContext.AuthUserId = authenticateUserResultDto.UserId;
            graphQlRequestContext.AuthUserUuid = authenticateUserResultDto.UserUuid;
        }
        catch (UsersException.Unauthorized)
        {
            // Invalid token behaves as an unauthenticated request; resolvers needing auth return 401.
        }
        return graphQlRequestContext;
    }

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
        response.Headers.Add("Access-Control-Allow-Methods", "POST, OPTIONS");
        response.Headers.Add("Access-Control-Allow-Headers", "Content-Type, Authorization");
        await response.WriteStringAsync(JsonSerializer.GetInstance().GetJson(body), Encoding.UTF8);
        return response;
    }
}
