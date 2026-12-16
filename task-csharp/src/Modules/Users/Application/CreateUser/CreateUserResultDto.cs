using System.Collections.Generic;
using System.Globalization;
using TaskCSharp.Core.Domain.Enums;
using TaskCSharp.Modules.Users.Domain.Enums;

namespace TaskCSharp.Modules.Users.Application.CreateUser;

public sealed class CreateUserResultDto
{
    public long Id { get; private set; }
    public string UserUuid { get; private set; } = "";
    public string UserName { get; private set; } = "";
    public string UserEmail { get; private set; } = "";
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public string ApiToken { get; private set; } = "";

    private CreateUserResultDto() { }

    public static CreateUserResultDto FromPrimitives(IDictionary<string, object?> primitives)
    {
        var createUserResultDto = new CreateUserResultDto();
        createUserResultDto.Id = GetLong(primitives, UsersKeyEnum.ID);
        createUserResultDto.UserUuid = GetString(primitives, UsersKeyEnum.USER_UUID);
        createUserResultDto.UserName = GetString(primitives, UsersKeyEnum.USER_NAME);
        createUserResultDto.UserEmail = GetString(primitives, UsersKeyEnum.USER_EMAIL);
        createUserResultDto.CreatedAt = GetDateTime(primitives, UsersKeyEnum.CREATED_AT);
        createUserResultDto.UpdatedAt = GetDateTime(primitives, UsersKeyEnum.UPDATED_AT);
        createUserResultDto.ApiToken = GetString(primitives, UsersKeyEnum.API_TOKEN);
        return createUserResultDto;
    }

    public IDictionary<string, object?> ToPrimitives() => new Dictionary<string, object?>
    {
        [UsersKeyEnum.USER_UUID] = UserUuid,
        [UsersKeyEnum.USER_NAME] = UserName,
        [UsersKeyEnum.USER_EMAIL] = UserEmail,
        [UsersKeyEnum.CREATED_AT] = CreatedAt.ToString(DateFormatEnum.DATE_TIME),
        [UsersKeyEnum.UPDATED_AT] = UpdatedAt.ToString(DateFormatEnum.DATE_TIME),
        [UsersKeyEnum.API_TOKEN] = ApiToken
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