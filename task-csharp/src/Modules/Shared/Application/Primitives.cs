using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

namespace TaskCSharp.Modules.Shared.Application;

/// <summary>
/// Helper for associative primitives dictionaries (the PHP associative array equivalent).
/// Mirrors Java: modules.shared.application.Primitives
/// </summary>
public static class Primitives
{
    private static readonly Regex LeadingIntPattern = new("^[+-]?\\d+", RegexOptions.Compiled);

    public static Dictionary<string, object?> Of(params object?[] keysAndValues)
    {
        var primitives = new Dictionary<string, object?>();
        for (var i = 0; i + 1 < keysAndValues.Length; i += 2)
            primitives[Convert.ToString(keysAndValues[i], CultureInfo.InvariantCulture) ?? ""] = keysAndValues[i + 1];
        return primitives;
    }

    public static Dictionary<string, object?> Merge(params IDictionary<string, object?>[] primitivesList)
    {
        var merged = new Dictionary<string, object?>();
        foreach (var primitives in primitivesList)
        {
            foreach (var keyValuePair in primitives)
                merged[keyValuePair.Key] = keyValuePair.Value;
        }
        return merged;
    }

    public static object? GetValueOrDefault(
        IDictionary<string, object?> primitives,
        string key,
        object? defaultValue) =>
        primitives.TryGetValue(key, out var value) && value != null ? value : defaultValue;

    public static string GetTrimmedString(object? value)
    {
        if (value is string stringValue) return stringValue.Trim();
        if (value is double doubleValue) return doubleValue.ToString(CultureInfo.InvariantCulture);
        if (value is float floatValue) return floatValue.ToString(CultureInfo.InvariantCulture);
        if (value is bool boolValue) return boolValue ? "1" : "";
        if (value is IFormattable formattable && value is not bool)
            return formattable.ToString(null, CultureInfo.InvariantCulture) ?? "";
        return "";
    }

    public static int GetInt(object? value)
    {
        if (value is null) return 0;
        if (value is bool boolValue) return boolValue ? 1 : 0;
        if (value is byte or sbyte or short or ushort or int or uint or long or ulong)
            return Convert.ToInt32(value, CultureInfo.InvariantCulture);
        if (value is float or double or decimal)
            return (int)Convert.ToDecimal(value, CultureInfo.InvariantCulture);
        if (value is string stringValue)
        {
            var match = LeadingIntPattern.Match(stringValue.Trim());
            if (!match.Success) return 0;
            return int.TryParse(match.Value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var parsed)
                ? parsed
                : 0;
        }
        return 0;
    }

    public static long GetLong(object? value)
    {
        if (value is null) return 0;
        if (value is bool boolValue) return boolValue ? 1 : 0;
        if (value is byte or sbyte or short or ushort or int or uint or long or ulong)
            return Convert.ToInt64(value, CultureInfo.InvariantCulture);
        if (value is float or double or decimal)
            return (long)Convert.ToDecimal(value, CultureInfo.InvariantCulture);
        if (value is string stringValue)
        {
            var match = LeadingIntPattern.Match(stringValue.Trim());
            if (!match.Success) return 0;
            return long.TryParse(match.Value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var parsed)
                ? parsed
                : 0;
        }
        return 0;
    }

    public static Dictionary<string, object?> GetPrimitives(object? value)
    {
        if (value is IDictionary<string, object?> dictionary)
            return new Dictionary<string, object?>(dictionary);
        return new Dictionary<string, object?>();
    }

    public static List<Dictionary<string, object?>> GetPrimitivesList(object? value)
    {
        var primitivesList = new List<Dictionary<string, object?>>();
        if (value is not System.Collections.IEnumerable enumerable || value is string)
            return primitivesList;

        foreach (var item in enumerable)
            primitivesList.Add(GetPrimitives(item));
        return primitivesList;
    }
}
