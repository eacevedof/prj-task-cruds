using TaskCSharp.Modules.Users.Domain.Enums;
using System.Collections.Generic;

namespace TaskCSharp.Modules.Users.Application.LogInUser;

/// <summary>
/// LogInUser DTO.
/// Mirrors PHP: LogInUserDto
/// </summary>
public sealed class LogInUserDto
{
    private LogInUserDto() { }
    public string UserName { get; private set; } = "";
    public string Password { get; private set; } = "";
    public long AuthUserId { get; private set; }
    public string? AuthUserUuid { get; private set; }

    public static LogInUserDto FromPrimitives(IDictionary<string, object?> primitives)
    {
        var logInUserDto = new LogInUserDto();
        logInUserDto.UserName = GetTrimmedString(primitives, UsersKeyEnum.USER_NAME_INPUT) ?? "";
        logInUserDto.Password = GetTrimmedString(primitives, UsersKeyEnum.PASSWORD) ?? "";
        logInUserDto.AuthUserId = GetLong(primitives, UsersKeyEnum.AUTH_USER_ID_INPUT);
        logInUserDto.AuthUserUuid = GetString(primitives, UsersKeyEnum.AUTH_USER_UUID_INPUT);
        return logInUserDto;
    }

    public IDictionary<string, object?> ToPrimitives() => new Dictionary<string, object?>
    {
        [UsersKeyEnum.USER_NAME_INPUT] = UserName,
        [UsersKeyEnum.PASSWORD] = Password,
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