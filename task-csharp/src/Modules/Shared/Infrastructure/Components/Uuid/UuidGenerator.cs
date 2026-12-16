using System.Globalization;
using System.Text.RegularExpressions;

namespace TaskCSharp.Modules.Shared.Infrastructure.Components.Uuid;

/// <summary>
/// UUID v4 and prefixed unique ids.
/// Mirrors Java: modules.shared.infrastructure.components.uuid.UuidGenerator
/// </summary>
public sealed class UuidGenerator
{
    private static readonly Regex UuidV4Pattern = new(
        "^[0-9a-f]{8}-[0-9a-f]{4}-4[0-9a-f]{3}-[89ab][0-9a-f]{3}-[0-9a-f]{12}$",
        RegexOptions.Compiled);
    private static readonly object UniqueIdLock = new();
    private static long _lastUniqueIdMicros;

    public static UuidGenerator GetInstance() => new();

    public string GetUuidV4() => Guid.NewGuid().ToString("D");

    public string GetUniqueIdWithPrefix(string prefix)
    {
        var now = DateTimeOffset.UtcNow;
        var nowMicros = now.ToUnixTimeSeconds() * 1_000_000L + now.Millisecond * 1_000L;
        long micros;
        lock (UniqueIdLock)
        {
            micros = Math.Max(_lastUniqueIdMicros + 1, nowMicros);
            _lastUniqueIdMicros = micros;
        }
        return prefix + string.Format(
            CultureInfo.InvariantCulture,
            "{0:x8}{1:x5}",
            micros / 1_000_000L,
            micros % 1_000_000L);
    }

    public bool IsUuidV4(string uuid) => UuidV4Pattern.IsMatch(uuid);
}
