using System.Collections.Generic;
using TaskCSharp.Modules.Shared.Application;
using TaskCSharp.Modules.Users.Domain.Enums;

namespace TaskCSharp.Modules.Users.Application.AuthenticateUser;

public sealed class AuthenticateUserDto : AbstractInputDto
{
    public string ApiToken { get; private set; } = "";

    private AuthenticateUserDto(IDictionary<string, object?> primitives) : base(primitives)
    {
        ApiToken = Primitives.GetTrimmedString(
            primitives.TryGetValue(UsersKeyEnum.API_TOKEN_INPUT, out var value) ? value : null);
    }

    public static AuthenticateUserDto FromPrimitives(IDictionary<string, object?> primitives) =>
        new(primitives);
}
