using System.Collections.Generic;
using TaskCSharp.Modules.Shared.Application;
using TaskCSharp.Modules.Users.Domain.Enums;

namespace TaskCSharp.Modules.Users.Application.AuthenticateUser;

public sealed class AuthenticateUserResultDto
{
    public long UserId { get; private set; }
    public string UserUuid { get; private set; } = "";

    private AuthenticateUserResultDto() { }

    public static AuthenticateUserResultDto FromPrimitives(IDictionary<string, object?> primitives)
    {
        var resultDto = new AuthenticateUserResultDto();
        resultDto.UserId = Primitives.GetLong(
            primitives.TryGetValue("userId", out var userIdValue) ? userIdValue : null);
        resultDto.UserUuid = Primitives.GetTrimmedString(
            primitives.TryGetValue("userUuid", out var userUuidValue) ? userUuidValue : null);
        return resultDto;
    }

    public IDictionary<string, object?> ToAuthPrimitives() => new Dictionary<string, object?>
    {
        [UsersKeyEnum.AUTH_USER_ID_INPUT] = UserId,
        [UsersKeyEnum.AUTH_USER_UUID_INPUT] = UserUuid
    };
}
