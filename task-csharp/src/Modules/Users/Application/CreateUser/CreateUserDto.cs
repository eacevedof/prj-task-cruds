using TaskCSharp.Modules.Users.Domain.Enums;
using System.Collections.Generic;
using TaskCSharp.Core.Domain.Rules;

namespace TaskCSharp.Modules.Users.Application.CreateUser;

/// <summary>
/// CreateUser DTO with validation.
/// Mirrors PHP: CreateUserDto
/// </summary>
public sealed class CreateUserDto
{
    private CreateUserDto() { }
    public string UserName { get; private set; } = "";
    public string UserEmail { get; private set; } = "";
    public string Password { get; private set; } = "";
    public long AuthUserId { get; private set; }
    public string? AuthUserUuid { get; private set; }

    // For GraphQL: receives primitives dict
    public static CreateUserDto FromPrimitives(IDictionary<string, object?> primitives)
    {
        var createUserDto = new CreateUserDto();
        createUserDto.UserName = GetTrimmedString(primitives, UsersKeyEnum.USER_NAME_INPUT) ?? "";
        createUserDto.UserEmail = GetTrimmedString(primitives, UsersKeyEnum.USER_EMAIL_INPUT) ?? "";
        createUserDto.Password = GetTrimmedString(primitives, UsersKeyEnum.PASSWORD) ?? "";
        createUserDto.AuthUserId = GetLong(primitives, UsersKeyEnum.AUTH_USER_ID_INPUT);
        createUserDto.AuthUserUuid = GetString(primitives, UsersKeyEnum.AUTH_USER_UUID_INPUT);
        return createUserDto;
    }

    public IDictionary<string, object?> ToPrimitives() => new Dictionary<string, object?>
    {
        [UsersKeyEnum.USER_NAME_INPUT] = UserName,
        [UsersKeyEnum.USER_EMAIL_INPUT] = UserEmail,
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