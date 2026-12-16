using System.Collections.Generic;
using TaskCSharp.Modules.Shared.Application;
using TaskCSharp.Modules.Shared.GraphQl;
using TaskCSharp.Modules.Shared.Infrastructure.Components.Json;

namespace TaskCSharp.Modules.GraphQl.Application.ExecuteGraphQlQuery;

/// <summary>
/// Body of POST /graphql: {query, variables?, operationName?}.
/// Mirrors Java: ExecuteGraphQlRequestDto
/// </summary>
public sealed class ExecuteGraphQlRequestDto
{
    public string Query { get; private set; } = "";
    public Dictionary<string, object?> Variables { get; private set; } = new();
    public string? OperationName { get; private set; }

    private ExecuteGraphQlRequestDto() { }

    public static ExecuteGraphQlRequestDto FromPrimitives(IDictionary<string, object?> primitives)
    {
        var operationName = Primitives.GetTrimmedString(
            primitives.TryGetValue(GraphQlEnum.KEY_OPERATION_NAME, out var operationNameValue) ? operationNameValue : null);
        return new ExecuteGraphQlRequestDto
        {
            Query = Primitives.GetTrimmedString(
                primitives.TryGetValue(GraphQlEnum.KEY_QUERY, out var queryValue) ? queryValue : null),
            Variables = GetVariablesAsMap(primitives.TryGetValue(GraphQlEnum.KEY_VARIABLES, out var variablesValue) ? variablesValue : null),
            OperationName = operationName.Length == 0 ? null : operationName
        };
    }

    private static Dictionary<string, object?> GetVariablesAsMap(object? variables)
    {
        if (variables is string variablesJson)
            variables = JsonSerializer.GetInstance().GetDecoded(variablesJson);
        return new Dictionary<string, object?>(Primitives.GetPrimitives(variables));
    }
}
