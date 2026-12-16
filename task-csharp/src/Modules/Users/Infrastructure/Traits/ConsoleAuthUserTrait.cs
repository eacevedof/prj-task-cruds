using System.Collections.Generic;
using TaskCSharp.Modules.Users.Application.AuthenticateConsoleUser;
using TaskCSharp.Modules.Users.Domain.Enums;

namespace TaskCSharp.Modules.Users.Infrastructure.Traits;

/// <summary>
/// Resolves the console owner account by user_uuid without API token.
/// </summary>
public sealed class ConsoleAuthUserTrait
{
    private readonly AuthenticateConsoleUserService _authenticateConsoleUserService;

    public ConsoleAuthUserTrait(AuthenticateConsoleUserService authenticateConsoleUserService) =>
        _authenticateConsoleUserService = authenticateConsoleUserService;

    public IDictionary<string, object?> TryToGetConsoleAuthUserPrimitivesOrFail(string userUuid)
    {
        var authenticateConsoleUserDto = AuthenticateConsoleUserDto.FromPrimitives(
            new Dictionary<string, object?>
            {
                [UsersKeyEnum.USER_UUID_INPUT] = userUuid
            });
        return _authenticateConsoleUserService.Invoke(authenticateConsoleUserDto).ToAuthPrimitives();
    }
}
