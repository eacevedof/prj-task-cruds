using System.Security.Cryptography;
using System.Text;

namespace TaskCSharp.Modules.Shared.Infrastructure.Components.Token;

/// <summary>
/// Opaque API token generation and SHA-256 hashing component.
/// </summary>
public sealed class TokenGenerator
{
    private const int TOKEN_BYTES = 32;

    public static TokenGenerator GetInstance() => new();

    public string GetNewToken() =>
        Convert.ToHexString(RandomNumberGenerator.GetBytes(TOKEN_BYTES)).ToLowerInvariant();

    public string GetTokenHash(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token))).ToLowerInvariant();
}
