using TaskCSharp.Modules.Users.Domain.Enums;
using System.Collections.Generic;

namespace TaskCSharp.Modules.Users.Application.RegenerateUserApiToken;

public sealed class RegenerateUserApiTokenDto
{
    private RegenerateUserApiTokenDto() { }
    public long AuthUserId { get; private set; }
    public string AuthUserUuid { get; private set; } = "";
    public string UserUuid { get; private set; } = "";

    public static RegenerateUserApiTokenDto FromPrimitives(IDictionary<string, object?> primitives)
    {
        var regenerateUserApiTokenDto = new RegenerateUserApiTokenDto();
        regenerateUserApiTokenDto.AuthUserId = GetLong(primitives, UsersKeyEnum.AUTH_USER_ID_INPUT);
        regenerateUserApiTokenDto.AuthUserUuid = GetTrimmedString(primitives, UsersKeyEnum.AUTH_USER_UUID_INPUT) ?? "";
        regenerateUserApiTokenDto.UserUuid = GetTrimmedString(primitives, UsersKeyEnum.USER_UUID_INPUT) ?? "";
        return regenerateUserApiTokenDto;
    }

    private static string? GetTrimmedString(IDictionary<string, object?> dict, string key) =>
        dict.TryGetValue(key, out var val) && val is string s ? s.Trim() : null;

    private static long GetLong(IDictionary<string, object?> dict, string key) =>
        dict.TryGetValue(key, out var val) && val is long l ? l : 0;
}
