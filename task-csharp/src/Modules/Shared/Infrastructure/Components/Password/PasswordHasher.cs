namespace TaskCSharp.Modules.Shared.Infrastructure.Components.Password;

/// <summary>
/// Password hashing/verification component (wraps BCrypt).
/// </summary>
public sealed class PasswordHasher
{
    public static PasswordHasher GetInstance() => new();

    public string GetPasswordHash(string password, int cost) =>
        BCrypt.Net.BCrypt.HashPassword(password, cost);

    public bool IsPasswordValid(string password, string? passwordHash) =>
        !string.IsNullOrEmpty(passwordHash) && BCrypt.Net.BCrypt.Verify(password, passwordHash);
}
