using System.Collections.Generic;
using TaskCSharp.Modules.Shared.GraphQl;

namespace TaskCSharp.Modules.GraphQl.Application.ExecuteGraphQlQuery;

/// <summary>
/// GraphQL response result DTO (immutable, built with FromPrimitives).
/// Mirrors Java: ExecuteGraphQlResultDto
/// </summary>
public sealed class ExecuteGraphQlResultDto
{
    public Dictionary<string, object?>? Data { get; private set; }
    public List<IDictionary<string, object?>>? Errors { get; private set; }
    public Dictionary<string, object?>? Extensions { get; private set; }

    private ExecuteGraphQlResultDto() { }

    public static ExecuteGraphQlResultDto FromPrimitives(IDictionary<string, object?> primitives)
    {
        var executeGraphQlResultDto = new ExecuteGraphQlResultDto();
        if (primitives.TryGetValue(GraphQlEnum.KEY_DATA, out var data) && data is Dictionary<string, object?> dataDictionary)
            executeGraphQlResultDto.Data = dataDictionary;
        if (primitives.TryGetValue(GraphQlEnum.KEY_ERRORS, out var errors) && errors is IEnumerable<IDictionary<string, object?>> errorList)
            executeGraphQlResultDto.Errors = new List<IDictionary<string, object?>>(errorList);
        if (primitives.TryGetValue(GraphQlEnum.KEY_EXTENSIONS, out var extensions) && extensions is Dictionary<string, object?> extensionsDictionary)
            executeGraphQlResultDto.Extensions = extensionsDictionary;
        return executeGraphQlResultDto;
    }

    public static ExecuteGraphQlResultDto FromErrorMessage(string message) =>
        new()
        {
            Errors =
            [
                new Dictionary<string, object?>
                {
                    [GraphQlEnum.KEY_MESSAGE] = message
                }
            ]
        };

    public IDictionary<string, object?> ToPrimitives()
    {
        var primitives = new Dictionary<string, object?>();
        if (Errors != null && Errors.Count > 0) primitives[GraphQlEnum.KEY_ERRORS] = Errors;
        if (Data != null) primitives[GraphQlEnum.KEY_DATA] = Data;
        if (Extensions != null) primitives[GraphQlEnum.KEY_EXTENSIONS] = Extensions;
        return primitives;
    }
}
