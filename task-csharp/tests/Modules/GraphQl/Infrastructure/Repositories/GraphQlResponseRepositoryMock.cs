using System.Collections.Generic;
using TaskCSharp.Modules.Shared.Application;
using TaskCSharp.Modules.Shared.GraphQl;
using TaskCSharp.Modules.Shared.Infrastructure.Components.Json;

namespace TaskCSharp.Tests.Modules.GraphQl.Infrastructure.Repositories;

/// <summary>
/// Reads a GraphQL response: {errors:[{message,extensions:{code,errors}}], data:{...}}.
/// Mirrors Java: GraphQlResponseRepositoryMock
/// </summary>
public sealed class GraphQlResponseRepositoryMock
{
    private readonly Dictionary<string, object?> _responseArray;

    public GraphQlResponseRepositoryMock(string responseContent) =>
        _responseArray = Primitives.GetPrimitives(JsonSerializer.GetInstance().GetDecoded(responseContent));

    public GraphQlResponseRepositoryMock(IDictionary<string, object?> responseArray) =>
        _responseArray = new Dictionary<string, object?>(responseArray);

    public static GraphQlResponseRepositoryMock FromBody(IDictionary<string, object?> body) => new(body);

    public Dictionary<string, object?> GetData() =>
        Primitives.GetPrimitives(_responseArray.TryGetValue(GraphQlEnum.KEY_DATA, out var data) ? data : null);

    public List<Dictionary<string, object?>> GetErrors() =>
        Primitives.GetPrimitivesList(_responseArray.TryGetValue(GraphQlEnum.KEY_ERRORS, out var errors) ? errors : null);

    public int GetFirstErrorCode() =>
        Primitives.GetInt(GetFirstErrorExtensions().TryGetValue(GraphQlEnum.KEY_EXTENSION_CODE, out var code) ? code : null);

    public List<string> GetFirstErrorDetails()
    {
        var errorDetails = new List<string>();
        var extensions = GetFirstErrorExtensions();
        if (extensions.TryGetValue(GraphQlEnum.KEY_ERRORS, out var errors) && errors is IEnumerable<object?> list)
        {
            foreach (var error in list)
                errorDetails.Add(Convert.ToString(error) ?? "");
        }
        return errorDetails;
    }

    private Dictionary<string, object?> GetFirstErrorExtensions()
    {
        var errors = GetErrors();
        if (errors.Count == 0) return new();
        return Primitives.GetPrimitives(errors[0].TryGetValue(GraphQlEnum.KEY_EXTENSIONS, out var extensions) ? extensions : null);
    }
}
