using TaskCSharp.Core.Domain.Rules;
using TaskCSharp.Modules.Shared.Infrastructure.Commands;
using TaskCSharp.Modules.Users.Application.DeleteUser;
using TaskCSharp.Modules.Users.Domain.Enums;
using TaskCSharp.Modules.Users.Infrastructure.Traits;

namespace TaskCSharp.Modules.Users.Infrastructure.Commands;

/// <summary>
/// bin/console user-delete --user_uuid=&lt;uuid&gt;
/// </summary>
public sealed class DeleteUserCommand : AbstractConsoleCommand
{
    private const string LOG_TITLE = "DeleteUserCommand::run";
    private readonly DeleteUserService _deleteUserService;
    private readonly ConsoleAuthUserTrait _consoleAuthUserTrait;

    public DeleteUserCommand(
        IReadOnlyList<string> input,
        DeleteUserService deleteUserService,
        ConsoleAuthUserTrait consoleAuthUserTrait)
        : base(input)
    {
        _deleteUserService = deleteUserService;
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
            var deleteUserDto = DeleteUserDto.FromPrimitives(primitives);
            var deleteUserResultDto = _deleteUserService.Invoke(deleteUserDto);
            PrintResult(deleteUserResultDto.ToPrimitives());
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
