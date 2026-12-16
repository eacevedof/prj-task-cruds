using System.Collections.Generic;
using TaskCSharp.Modules.Shared.Application;
using TaskCSharp.Modules.Users.Domain.Enums;

namespace TaskCSharp.Modules.Users.Application.RegenerateUserApiToken;

public sealed class RegenerateUserApiTokenResultDto
{
    public string UserUuid { get; private set; } = "";
    public string ApiToken { get; private set; } = "";

    private RegenerateUserApiTokenResultDto() { }

    public static RegenerateUserApiTokenResultDto FromPrimitives(IDictionary<string, object?> primitives)
    {
        var resultDto = new RegenerateUserApiTokenResultDto();
        resultDto.UserUuid = Primitives.GetTrimmedString(
            primitives.TryGetValue(UsersKeyEnum.USER_UUID, out var uuidValue) ? uuidValue : null);
        resultDto.ApiToken = Primitives.GetTrimmedString(
            primitives.TryGetValue(UsersKeyEnum.API_TOKEN, out var tokenValue) ? tokenValue : null);
        return resultDto;
    }

    public IDictionary<string, object?> ToPrimitives() => new Dictionary<string, object?>
    {
        [UsersKeyEnum.USER_UUID] = UserUuid,
        [UsersKeyEnum.API_TOKEN] = ApiToken
    };
}
