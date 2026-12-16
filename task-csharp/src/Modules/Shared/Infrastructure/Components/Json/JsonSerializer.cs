using System.Text.Json;
using System.Text.Json.Serialization;

namespace TaskCSharp.Modules.Shared.Infrastructure.Components.Json;

/// <summary>
/// JSON helper with 4-space pretty output and null serialization.
/// Mirrors Java: modules.shared.infrastructure.components.json.JsonSerializer
/// </summary>
public sealed class JsonSerializer
{
    private static readonly System.Text.Json.JsonSerializerOptions CompactOptions = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.Never
    };

    private static readonly System.Text.Json.JsonSerializerOptions PrettyOptions = new()
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.Never
    };

    public static JsonSerializer GetInstance() => new();

    public string GetJson(object? value) =>
        System.Text.Json.JsonSerializer.Serialize(value, CompactOptions);

    public string GetPrettyJson(object? value) =>
        System.Text.Json.JsonSerializer.Serialize(value, PrettyOptions);

    public object? GetDecoded(string json)
    {
        try
        {
            using var document = JsonDocument.Parse(json);
            return ToObject(document.RootElement);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static object? ToObject(JsonElement element) => element.ValueKind switch
    {
        JsonValueKind.Object => element.EnumerateObject()
            .ToDictionary(property => property.Name, property => ToObject(property.Value)),
        JsonValueKind.Array => element.EnumerateArray().Select(ToObject).ToList(),
        JsonValueKind.String => element.GetString(),
        JsonValueKind.Number => element.TryGetInt64(out var longValue) ? longValue : element.GetDouble(),
        JsonValueKind.True => true,
        JsonValueKind.False => false,
        _ => null
    };
}
