using TaskCSharp.Modules.Users.Domain.Enums;
using System.Collections.Generic;

namespace TaskCSharp.Modules.Users.Application.DeleteUser;

/// <summary>
/// DeleteUser DTO.
/// Mirrors PHP: DeleteUserDto
/// </summary>
public sealed class DeleteUserDto
{
    private DeleteUserDto() { }
    public string UserUuid { get; private set; } = "";
    public long AuthUserId { get; private set; }
    public string? AuthUserUuid { get; private set; }

    public static DeleteUserDto FromPrimitives(IDictionary<string, object?> primitives)
    {
        var deleteUserDto = new DeleteUserDto();
        deleteUserDto.UserUuid = GetTrimmedString(primitives, UsersKeyEnum.USER_UUID_INPUT) ?? "";
        deleteUserDto.AuthUserId = GetLong(primitives, UsersKeyEnum.AUTH_USER_ID_INPUT);
        deleteUserDto.AuthUserUuid = GetString(primitives, UsersKeyEnum.AUTH_USER_UUID_INPUT);
        return deleteUserDto;
    }

    public IDictionary<string, object?> ToPrimitives() => new Dictionary<string, object?>
    {
        [UsersKeyEnum.USER_UUID_INPUT] = UserUuid,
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