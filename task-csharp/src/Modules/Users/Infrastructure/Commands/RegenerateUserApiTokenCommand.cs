using TaskCSharp.Core.Domain.Rules;
using TaskCSharp.Modules.Shared.Infrastructure.Commands;
using TaskCSharp.Modules.Users.Application.RegenerateUserApiToken;
using TaskCSharp.Modules.Users.Domain.Enums;
using TaskCSharp.Modules.Users.Infrastructure.Traits;

namespace TaskCSharp.Modules.Users.Infrastructure.Commands;

/// <summary>
/// bin/console user-regenerate-api-token --user_uuid=&lt;uuid&gt;
/// </summary>
public sealed class RegenerateUserApiTokenCommand : AbstractConsoleCommand
{
    private const string LOG_TITLE = "RegenerateUserApiTokenCommand::run";
    private readonly RegenerateUserApiTokenService _regenerateUserApiTokenService;
    private readonly ConsoleAuthUserTrait _consoleAuthUserTrait;

    public RegenerateUserApiTokenCommand(
        IReadOnlyList<string> input,
        RegenerateUserApiTokenService regenerateUserApiTokenService,
        ConsoleAuthUserTrait consoleAuthUserTrait)
        : base(input)
    {
        _regenerateUserApiTokenService = regenerateUserApiTokenService;
        _consoleAuthUserTrait = consoleAuthUserTrait;
    }

    public override void Run()
    {
        try
        {
            var userUuid = GetOptionValue(UsersKeyEnum.USER_UUID);
            var primitives = new Dictionary<string, object?>(_consoleAuthUserTrait.TryToGetConsoleAuthUserPrimitivesOrFail(userUuid))
            {
                [UsersKeyEnum.USER_UUID_INPUT] = userUuid
            };
            var regenerateUserApiTokenDto = RegenerateUserApiTokenDto.FromPrimitives(primitives);
            var regenerateUserApiTokenResultDto = _regenerateUserApiTokenService.Invoke(regenerateUserApiTokenDto);
            PrintResult(regenerateUserApiTokenResultDto.ToPrimitives());
        }
        catch (AppException appException)
        {
            ExitWithDomainError(appException);
        }
        catch (Exception exception)
        {
            ExitWithUnexpectedError(exception, LOG_TITLE);
        }
    }
}
