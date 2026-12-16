using System.Collections.Generic;
using TaskCSharp.Modules.Users.Domain.Enums;

namespace TaskCSharp.Modules.Users.Application.AuthenticateConsoleUser;

public sealed class AuthenticateConsoleUserDto
{
    public string UserUuid { get; private set; } = "";

    private AuthenticateConsoleUserDto() { }

    public static AuthenticateConsoleUserDto FromPrimitives(IDictionary<string, object?> primitives)
    {
        var authenticateConsoleUserDto = new AuthenticateConsoleUserDto();
        authenticateConsoleUserDto.UserUuid =
            primitives.TryGetValue(UsersKeyEnum.USER_UUID_INPUT, out var value) && value is string stringValue
                ? stringValue.Trim()
                : "";
        return authenticateConsoleUserDto;
    }
}
