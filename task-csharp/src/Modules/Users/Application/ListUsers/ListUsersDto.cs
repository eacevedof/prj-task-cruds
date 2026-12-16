using TaskCSharp.Modules.Users.Domain.Enums;
using System.Collections.Generic;

namespace TaskCSharp.Modules.Users.Application.ListUsers;

/// <summary>
/// ListUsers DTO.
/// Mirrors PHP: ListUsersDto
/// </summary>
public sealed class ListUsersDto
{
    private ListUsersDto() { }
    public int Page { get; private set; } = 1;
    public int PageSize { get; private set; } = 20;
    public long AuthUserId { get; private set; }
    public string? AuthUserUuid { get; private set; }

    public static ListUsersDto FromPrimitives(IDictionary<string, object?> primitives)
    {
        var listUsersDto = new ListUsersDto();
        listUsersDto.Page = GetInt(primitives, "page", 1);
        listUsersDto.PageSize = GetInt(primitives, "pageSize", 20);
        listUsersDto.AuthUserId = GetLong(primitives, UsersKeyEnum.AUTH_USER_ID_INPUT);
        listUsersDto.AuthUserUuid = GetString(primitives, UsersKeyEnum.AUTH_USER_UUID_INPUT);
        return listUsersDto;
    }

    public IDictionary<string, object?> ToPrimitives() => new Dictionary<string, object?>
    {
        ["page"] = Page,
        ["pageSize"] = PageSize,
        [UsersKeyEnum.AUTH_USER_ID_INPUT] = AuthUserId,
        [UsersKeyEnum.AUTH_USER_UUID_INPUT] = AuthUserUuid
    };

    private static int GetInt(IDictionary<string, object?> dict, string key, int defaultValue) =>
        dict.TryGetValue(key, out var val) && val is long l ? (int)l : defaultValue;

    private static long GetLong(IDictionary<string, object?> dict, string key) =>
        dict.TryGetValue(key, out var val) && val is long l ? l : 0;

    private static string? GetString(IDictionary<string, object?> dict, string key) =>
        dict.TryGetValue(key, out var val) && val is string s ? s : null;
}