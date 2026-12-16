using System.Collections.Generic;
using TaskCSharp.Modules.Shared.Application;
using TaskCSharp.Modules.Users.Domain.Enums;

namespace TaskCSharp.Modules.Users.Application.GetUser;

public sealed class GetUserDto : AbstractInputDto
{
    public long AuthUserId { get; private set; }
    public string AuthUserUuid { get; private set; } = "";
    public string UserUuid { get; private set; } = "";

    private GetUserDto(IDictionary<string, object?> primitives) : base(primitives)
    {
        AuthUserId = Primitives.GetLong(
            primitives.TryGetValue(UsersKeyEnum.AUTH_USER_ID_INPUT, out var authUserIdValue) ? authUserIdValue : null);
        AuthUserUuid = Primitives.GetTrimmedString(
            primitives.TryGetValue(UsersKeyEnum.AUTH_USER_UUID_INPUT, out var authUserUuidValue) ? authUserUuidValue : null);
        UserUuid = Primitives.GetTrimmedString(
            primitives.TryGetValue(UsersKeyEnum.USER_UUID_INPUT, out var userUuidValue) ? userUuidValue : null);
    }

    public static GetUserDto FromPrimitives(IDictionary<string, object?> primitives) => new(primitives);
}
