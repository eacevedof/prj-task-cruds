using TaskCSharp.Core.Domain.Rules;
using TaskCSharp.Modules.Shared.Infrastructure.Commands;
using TaskCSharp.Modules.Users.Application.UpdateUser;
using TaskCSharp.Modules.Users.Domain.Enums;
using TaskCSharp.Modules.Users.Infrastructure.Traits;

namespace TaskCSharp.Modules.Users.Infrastructure.Commands;

/// <summary>
/// bin/console user-update --user_uuid=... --user_name=... --user_email=...
/// </summary>
public sealed class UpdateUserCommand : AbstractConsoleCommand
{
    private readonly UpdateUserService _updateUserService;
    private readonly ConsoleAuthUserTrait _consoleAuthUserTrait;

    public UpdateUserCommand(
        IReadOnlyList<string> input,
        UpdateUserService updateUserService,
        ConsoleAuthUserTrait consoleAuthUserTrait)
        : base(input)
    {
        _updateUserService = updateUserService;
        _consoleAuthUserTrait = consoleAuthUserTrait;
    }

    public override void Run()
    {
        try
        {
            var userUuid = GetOptionValue(UsersKeyEnum.USER_UUID);
            var primitives = new Dictionary<string, object?>(_consoleAuthUserTrait.TryToGetConsoleAuthUserPrimitivesOrFail(userUuid))
            {
                [UsersKeyEnum.USER_UUID_INPUT] = userUuid,
                [UsersKeyEnum.USER_NAME_INPUT] = GetOptionValue(UsersKeyEnum.USER_NAME),
                [UsersKeyEnum.USER_EMAIL_INPUT] = GetOptionValue(UsersKeyEnum.USER_EMAIL)
            };
            var updateUserDto = UpdateUserDto.FromPrimitives(primitives);
            var updateUserResultDto = _updateUserService.Invoke(updateUserDto);
            PrintResult(updateUserResultDto.ToPrimitives());
        }
        catch (AppException appException)
        {
            ExitWithDomainError(appException);
        }
        catch (Exception exception)
        {
            ExitWithUnexpectedError(exception, "UpdateUserCommand::run");
        }
    }
}
