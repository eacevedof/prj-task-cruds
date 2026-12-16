using TaskCSharp.Modules.Users.Domain.Enums;
using GraphQL;
using GraphQL.Resolvers;
using TaskCSharp.Modules.Users.Application.CreateUser;
using TaskCSharp.Modules.Shared.GraphQl;

namespace TaskCSharp.Modules.Users.Infrastructure.Controllers;

public sealed class CreateUserGraphQlController : IFieldResolver
{
    private readonly CreateUserService _service;

    public CreateUserGraphQlController(CreateUserService service) => _service = service;

    public ValueTask<object?> ResolveAsync(IResolveFieldContext context)
    {
        var args = context.GetArguments();
        var createUserDto = CreateUserDto.FromPrimitives(new Dictionary<string, object?>
        {
            [UsersKeyEnum.USER_NAME_INPUT] = args.GetStringArg(UsersKeyEnum.USER_NAME) ?? "",
            [UsersKeyEnum.USER_EMAIL_INPUT] = args.GetStringArg(UsersKeyEnum.USER_EMAIL) ?? "",
            [UsersKeyEnum.PASSWORD] = args.GetStringArg(UsersKeyEnum.PASSWORD) ?? ""
        });
        var createUserResultDto = _service.Invoke(createUserDto);
        return ValueTask.FromResult<object?>(createUserResultDto.ToPrimitives());
    }

    public object? Resolve(IResolveFieldContext context) => ResolveAsync(context).GetAwaiter().GetResult();
}
