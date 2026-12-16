using TaskCSharp.Modules.Users.Domain.Enums;
using System.Collections.Generic;

namespace TaskCSharp.Modules.Users.Application.UpdateUser;

/// <summary>
/// UpdateUser DTO.
/// Mirrors PHP: UpdateUserDto
/// </summary>
public sealed class UpdateUserDto
{
    private UpdateUserDto() { }
    public string UserUuid { get; private set; } = "";
    public string? UserName { get; private set; }
    public string? UserEmail { get; private set; }
    public long AuthUserId { get; private set; }
    public string? AuthUserUuid { get; private set; }

    public static UpdateUserDto FromPrimitives(IDictionary<string, object?> primitives)
    {
        var updateUserDto = new UpdateUserDto();
        updateUserDto.UserUuid = GetTrimmedString(primitives, UsersKeyEnum.USER_UUID_INPUT) ?? "";
        updateUserDto.UserName = GetTrimmedString(primitives, UsersKeyEnum.USER_NAME_INPUT);
        updateUserDto.UserEmail = GetTrimmedString(primitives, UsersKeyEnum.USER_EMAIL_INPUT);
        updateUserDto.AuthUserId = GetLong(primitives, UsersKeyEnum.AUTH_USER_ID_INPUT);
        updateUserDto.AuthUserUuid = GetString(primitives, UsersKeyEnum.AUTH_USER_UUID_INPUT);
        return updateUserDto;
    }

    public IDictionary<string, object?> ToPrimitives() => new Dictionary<string, object?>
    {
        [UsersKeyEnum.USER_UUID_INPUT] = UserUuid,
        [UsersKeyEnum.USER_NAME_INPUT] = UserName,
        [UsersKeyEnum.USER_EMAIL_INPUT] = UserEmail,
        [UsersKeyEnum.AUTH_USER_ID_INPUT] = AuthUserId,
        [UsersKeyEnum.AUTH_USER_UUID_INPUT] = AuthUserUuid
    };

    private static string? GetTrimmedString(IDictionary<string, object?> dict, string key) =>
        dict.TryGetValue(key, out var val) && val is string s ? s.Trim() : null;

    private static long GetLong(IDictionary<string, object?> dict, string key) =>
        dict.TryGetValue(key, out var val) && val is long l ? l : 0;

    private static string? GetString(IDictionary<string, object?> dict, string key) =>
        dict.TryGetValue(key, out var val) && val is string s ? s : null;
}