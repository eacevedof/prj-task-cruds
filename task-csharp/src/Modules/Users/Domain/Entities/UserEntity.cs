using System.Collections.Generic;
using TaskCSharp.Core.Domain.Enums;
using TaskCSharp.Modules.Users.Domain.Enums;

namespace TaskCSharp.Modules.Users.Domain.Entities;

/// <summary>
/// User entity with domain logic.
/// Mirrors PHP: UserEntity
/// </summary>
public sealed class UserEntity
{
    public const string USER_UUID_PREFIX = "user-";

    public long Id { get; internal set; }
    public string UserUuid { get; internal set; } = "";
    public string UserName { get; internal set; } = "";
    public string UserEmail { get; internal set; } = "";
    public string? ApiTokenHash { get; internal set; }
    public string? PasswordHash { get; internal set; }
    public DateTime CreatedAt { get; internal set; }
    public DateTime UpdatedAt { get; internal set; }

    internal UserEntity() { }

    public static UserEntity Create(string userName, string userEmail, string passwordHash)
    {
        var now = DateTime.UtcNow;
        return new UserEntity
        {
            UserUuid = USER_UUID_PREFIX + Guid.NewGuid().ToString("N")[..32],
            UserName = userName,
            UserEmail = userEmail,
            PasswordHash = passwordHash,
            CreatedAt = now,
            UpdatedAt = now
        };
    }

    public void Update(string userName, string userEmail)
    {
        UserName = userName;
        UserEmail = userEmail;
        UpdatedAt = DateTime.UtcNow;
    }

    public void RotateToken(string newTokenHash)
    {
        ApiTokenHash = newTokenHash;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdatePassword(string newPasswordHash)
    {
        PasswordHash = newPasswordHash;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Delete() => ApiTokenHash = null;

    public IDictionary<string, object?> ToPrimitives() => new Dictionary<string, object?>
    {
        [UsersKeyEnum.ID] = Id,
        [UsersKeyEnum.USER_UUID] = UserUuid,
        [UsersKeyEnum.USER_NAME] = UserName,
        [UsersKeyEnum.USER_EMAIL] = UserEmail,
        [UsersKeyEnum.CREATED_AT] = CreatedAt.ToString(DateFormatEnum.DATE_TIME),
        [UsersKeyEnum.UPDATED_AT] = UpdatedAt.ToString(DateFormatEnum.DATE_TIME)
    };
}
