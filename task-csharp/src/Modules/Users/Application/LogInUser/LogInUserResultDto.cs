using System.Collections.Generic;
using System.Globalization;
using TaskCSharp.Core.Domain.Enums;
using TaskCSharp.Modules.Users.Domain.Enums;

namespace TaskCSharp.Modules.Users.Application.LogInUser;

public sealed class LogInUserResultDto
{
    public string UserUuid { get; private set; } = "";
    public string UserName { get; private set; } = "";
    public string UserEmail { get; private set; } = "";
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public string ApiToken { get; private set; } = "";

    private LogInUserResultDto() { }

    public static LogInUserResultDto FromPrimitives(IDictionary<string, object?> primitives)
    {
        var logInUserResultDto = new LogInUserResultDto();
        logInUserResultDto.UserUuid = GetString(primitives, UsersKeyEnum.USER_UUID);
        logInUserResultDto.UserName = GetString(primitives, UsersKeyEnum.USER_NAME);
        logInUserResultDto.UserEmail = GetString(primitives, UsersKeyEnum.USER_EMAIL);
        logInUserResultDto.CreatedAt = GetDateTime(primitives, UsersKeyEnum.CREATED_AT);
        logInUserResultDto.UpdatedAt = GetDateTime(primitives, UsersKeyEnum.UPDATED_AT);
        logInUserResultDto.ApiToken = GetString(primitives, UsersKeyEnum.API_TOKEN);
        return logInUserResultDto;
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

    public IDictionary<string, object?> ToUserPrimitives() => ToPrimitives();

    private static string GetString(IDictionary<string, object?> primitives, string key) =>
        primitives.TryGetValue(key, out var value) && value is string stringValue ? stringValue.Trim() : "";

    private static DateTime GetDateTime(IDictionary<string, object?> primitives, string key) =>
        primitives.TryGetValue(key, out var value) && value is string dateTimeValue
            ? DateTime.ParseExact(dateTimeValue, DateFormatEnum.DATE_TIME, CultureInfo.InvariantCulture)
            : DateTime.MinValue;
}
