using GraphQL;
using GraphQL.Resolvers;
using TaskCSharp.Modules.Shared.GraphQl;
using TaskCSharp.Modules.Users.Application.LogInUser;
using TaskCSharp.Modules.Users.Domain.Enums;

namespace TaskCSharp.Modules.Users.Infrastructure.Controllers;

public sealed class LogInUserGraphQlController : IFieldResolver
{
    private readonly LogInUserService _service;

    public LogInUserGraphQlController(LogInUserService service) => _service = service;

    public ValueTask<object?> ResolveAsync(IResolveFieldContext context)
    {
        var args = context.GetArguments();
        var logInUserDto = LogInUserDto.FromPrimitives(new Dictionary<string, object?>
        {
            [UsersKeyEnum.USER_NAME_INPUT] = args.GetStringArg(UsersKeyEnum.USER_NAME) ?? "",
            [UsersKeyEnum.PASSWORD] = args.GetStringArg(UsersKeyEnum.PASSWORD) ?? ""
        });
        var logInUserResultDto = _service.Invoke(logInUserDto);
        return ValueTask.FromResult<object?>(logInUserResultDto.ToPrimitives());
    }

    public object? Resolve(IResolveFieldContext context) => ResolveAsync(context).GetAwaiter().GetResult();
}
