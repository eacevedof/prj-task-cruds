using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace TaskCSharp.Core.Infrastructure.Http;

/// <summary>
/// Converts JSON request bodies into CLR primitive dictionaries
/// (string, long, double, bool, null, dictionaries and lists).
/// </summary>
public static class JsonPrimitives
{
    public static IDictionary<string, object?> ParseObject(string body)
    {
        using var document = JsonDocument.Parse(body);
        if (document.RootElement.ValueKind != JsonValueKind.Object)
            return new Dictionary<string, object?>();

        return document.RootElement.EnumerateObject()
            .ToDictionary(p => p.Name, p => ConvertValue(p.Value));
    }

    private static object? ConvertValue(JsonElement element) => element.ValueKind switch
    {
        JsonValueKind.Object => element.EnumerateObject()
            .ToDictionary(p => p.Name, p => ConvertValue(p.Value)),
        JsonValueKind.Array => element.EnumerateArray().Select(ConvertValue).ToList(),
        JsonValueKind.String => element.GetString(),
        JsonValueKind.Number => element.TryGetInt64(out var l)
            ? (l >= int.MinValue && l <= int.MaxValue ? (object)(int)l : l)
            : element.GetDouble(),
        JsonValueKind.True => true,
        JsonValueKind.False => false,
        JsonValueKind.Null or JsonValueKind.Undefined => null,
        _ => element.GetRawText()
    };
}
