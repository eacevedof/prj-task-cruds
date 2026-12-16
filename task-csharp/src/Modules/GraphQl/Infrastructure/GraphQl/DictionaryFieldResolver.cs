using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;
using GraphQL;
using GraphQL.Resolvers;

namespace TaskCSharp.Modules.GraphQl.Infrastructure.GraphQl;

/// <summary>
/// Default field resolver that supports primitive dictionaries (ToPrimitives)
/// as well as regular CLR objects.
/// </summary>
public sealed class DictionaryFieldResolver : IFieldResolver
{
    public ValueTask<object?> ResolveAsync(IResolveFieldContext context)
    {
        var fieldName = context.FieldDefinition.Name;

        if (context.Source is IDictionary<string, object?> dict)
            return ValueTask.FromResult(dict.TryGetValue(fieldName, out var value) ? value : null);

        if (context.Source is IDictionary<string, object> legacyDict)
            return ValueTask.FromResult(legacyDict.TryGetValue(fieldName, out var value) ? value : null);

        if (context.Source == null)
            return ValueTask.FromResult<object?>(null);

        var property = context.Source.GetType().GetProperty(
            fieldName,
            BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

        return ValueTask.FromResult(property?.GetValue(context.Source));
    }
}
