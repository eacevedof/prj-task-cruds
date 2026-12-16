using TaskCSharp.Core.Domain.Rules;
using TaskCSharp.Modules.Shared.Infrastructure.Commands;
using TaskCSharp.Modules.Users.Application.CreateUser;
using TaskCSharp.Modules.Users.Domain.Enums;

namespace TaskCSharp.Modules.Users.Infrastructure.Commands;

/// <summary>
/// bin/console user-create --user_name=... --user_email=... --password=...
/// </summary>
public sealed class CreateUserCommand : AbstractConsoleCommand
{
    private readonly CreateUserService _createUserService;

    public CreateUserCommand(IReadOnlyList<string> input, CreateUserService createUserService)
        : base(input)
    {
        _createUserService = createUserService;
    }

    public override void Run()
    {
        try
        {
            var createUserDto = CreateUserDto.FromPrimitives(new Dictionary<string, object?>
            {
                [UsersKeyEnum.USER_NAME_INPUT] = GetOptionValue(UsersKeyEnum.USER_NAME),
                [UsersKeyEnum.USER_EMAIL_INPUT] = GetOptionValue(UsersKeyEnum.USER_EMAIL),
                [UsersKeyEnum.PASSWORD] = GetOptionValue(UsersKeyEnum.PASSWORD)
            });
            var createUserResultDto = _createUserService.Invoke(createUserDto);
            PrintResult(createUserResultDto.ToPrimitives());
        }
        catch (AppException appException)
        {
            ExitWithDomainError(appException);
        }
        catch (Exception exception)
        {
            ExitWithUnexpectedError(exception, "CreateUserCommand::run");
        }
    }
}
