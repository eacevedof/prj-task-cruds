using System.Collections.Generic;

namespace TaskCSharp.Modules.Shared.GraphQl;

public static class GraphQlArguments
{
    public static string? GetStringArg(this IDictionary<string, object?> arguments, string key) =>
        arguments.TryGetValue(key, out var value) && value is string stringValue
            ? stringValue.Trim()
            : null;

    public static long GetLongArg(this IDictionary<string, object?> arguments, string key)
    {
        if (!arguments.TryGetValue(key, out var value) || value == null)
            return 0;
        if (value is long longValue) return longValue;
        if (value is int intValue) return intValue;
        if (value is string stringValue && long.TryParse(stringValue, out var parsedLong)) return parsedLong;
        return 0;
    }

    public static int GetIntArg(
        this IDictionary<string, object?> arguments,
        string key,
        int defaultValue = 0)
    {
        if (!arguments.TryGetValue(key, out var value) || value == null)
            return defaultValue;
        if (value is int intValue) return intValue;
        if (value is long longValue) return (int)longValue;
        if (value is string stringValue && int.TryParse(stringValue, out var parsedInt)) return parsedInt;
        return defaultValue;
    }

    public static IDictionary<string, object?> GetObjectArg(
        this IDictionary<string, object?> arguments,
        string key)
    {
        if (arguments.TryGetValue(key, out var value) &&
            value is IDictionary<string, object?> dictionary)
        {
            return dictionary;
        }
        return new Dictionary<string, object?>();
    }
}
