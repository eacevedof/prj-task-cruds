using System.Collections.Generic;
using System.Globalization;
using TaskCSharp.Core.Domain.Enums;
using TaskCSharp.Modules.Users.Domain.Enums;

namespace TaskCSharp.Modules.Users.Application.UpdateUser;

public sealed class UpdateUserResultDto
{
    public long Id { get; private set; }
    public string UserUuid { get; private set; } = "";
    public string UserName { get; private set; } = "";
    public string UserEmail { get; private set; } = "";
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    private UpdateUserResultDto() { }

    public static UpdateUserResultDto FromPrimitives(IDictionary<string, object?> primitives)
    {
        var updateUserResultDto = new UpdateUserResultDto();
        updateUserResultDto.Id = GetLong(primitives, UsersKeyEnum.ID);
        updateUserResultDto.UserUuid = GetString(primitives, UsersKeyEnum.USER_UUID);
        updateUserResultDto.UserName = GetString(primitives, UsersKeyEnum.USER_NAME);
        updateUserResultDto.UserEmail = GetString(primitives, UsersKeyEnum.USER_EMAIL);
        updateUserResultDto.CreatedAt = GetDateTime(primitives, UsersKeyEnum.CREATED_AT);
        updateUserResultDto.UpdatedAt = GetDateTime(primitives, UsersKeyEnum.UPDATED_AT);
        return updateUserResultDto;
    }

    public IDictionary<string, object?> ToPrimitives() => new Dictionary<string, object?>
    {
        [UsersKeyEnum.USER_UUID] = UserUuid,
        [UsersKeyEnum.USER_NAME] = UserName,
        [UsersKeyEnum.USER_EMAIL] = UserEmail,
        [UsersKeyEnum.CREATED_AT] = CreatedAt.ToString(DateFormatEnum.DATE_TIME),
        [UsersKeyEnum.UPDATED_AT] = UpdatedAt.ToString(DateFormatEnum.DATE_TIME)
    };

    private static string GetString(IDictionary<string, object?> primitives, string key) =>
        primitives.TryGetValue(key, out var value) && value is string stringValue ? stringValue.Trim() : "";

    private static long GetLong(IDictionary<string, object?> primitives, string key) =>
        primitives.TryGetValue(key, out var value) && value is long longValue ? longValue : 0;

    private static DateTime GetDateTime(IDictionary<string, object?> primitives, string key) =>
        primitives.TryGetValue(key, out var value) && value is string dateTimeValue
            ? DateTime.ParseExact(dateTimeValue, DateFormatEnum.DATE_TIME, CultureInfo.InvariantCulture)
            : DateTime.MinValue;
}