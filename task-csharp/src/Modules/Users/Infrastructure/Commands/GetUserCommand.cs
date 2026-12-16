using TaskCSharp.Core.Domain.Rules;
using TaskCSharp.Modules.Shared.Infrastructure.Commands;
using TaskCSharp.Modules.Users.Application.GetUser;
using TaskCSharp.Modules.Users.Domain.Enums;
using TaskCSharp.Modules.Users.Infrastructure.Traits;

namespace TaskCSharp.Modules.Users.Infrastructure.Commands;

/// <summary>
/// bin/console user-get --user_uuid=&lt;uuid&gt;
/// </summary>
public sealed class GetUserCommand : AbstractConsoleCommand
{
    private const string LOG_TITLE = "GetUserCommand::run";
    private readonly GetUserService _getUserService;
    private readonly ConsoleAuthUserTrait _consoleAuthUserTrait;

    public GetUserCommand(
        IReadOnlyList<string> input,
        GetUserService getUserService,
        ConsoleAuthUserTrait consoleAuthUserTrait)
        : base(input)
    {
        _getUserService = getUserService;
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
            var getUserDto = GetUserDto.FromPrimitives(primitives);
            var getUserResultDto = _getUserService.Invoke(getUserDto);
            PrintResult(getUserResultDto.ToPrimitives());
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
