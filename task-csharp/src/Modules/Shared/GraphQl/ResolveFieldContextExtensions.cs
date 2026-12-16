using System.Collections.Generic;
using GraphQL;

namespace TaskCSharp.Modules.Shared.GraphQl;

/// <summary>
/// Helpers for GraphQL field resolvers.
/// </summary>
public static class ResolveFieldContextExtensions
{
    public static IDictionary<string, object?> GetArguments(this IResolveFieldContext resolveFieldContext)
    {
        var arguments = new Dictionary<string, object?>();
        if (resolveFieldContext.Arguments == null)
            return arguments;

        foreach (var argument in resolveFieldContext.Arguments)
            arguments[argument.Key] = argument.Value.Value;

        return arguments;
    }
}
