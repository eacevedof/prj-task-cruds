using Microsoft.Extensions.Configuration;

namespace TaskCSharp.Core.Infrastructure.Global;

/// <summary>
/// Typed environment variable reader.
/// Mirrors PHP: EnvironmentReaderRawRepository
/// </summary>
public sealed class EnvReader
{
    private readonly IConfiguration _config;

    public EnvReader(IConfiguration config) => _config = config;

    public string GetString(string key, string? defaultValue = null) =>
        _config[key] ?? defaultValue ?? throw new InvalidOperationException($"Env var '{key}' not set");

    public int GetInt(string key, int defaultValue = 0) =>
        int.TryParse(_config[key], out var value) ? value : defaultValue;

    public bool GetBool(string key, bool defaultValue = false) =>
        bool.TryParse(_config[key], out var value) ? value : defaultValue;

    public T GetEnum<T>(string key, T defaultValue) where T : struct, Enum =>
        Enum.TryParse(_config[key], true, out T value) ? value : defaultValue;
}