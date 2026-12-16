using TaskCSharp.Modules.Users.Domain.Enums;
using GraphQL;
using GraphQL.Resolvers;
using TaskCSharp.Modules.Shared.GraphQl;
using TaskCSharp.Modules.Users.Application.UpdateUser;

namespace TaskCSharp.Modules.Users.Infrastructure.Controllers;

public sealed class UpdateUserGraphQlController : IFieldResolver
{
    private readonly UpdateUserService _service;

    public UpdateUserGraphQlController(UpdateUserService service) => _service = service;

    public ValueTask<object?> ResolveAsync(IResolveFieldContext context)
    {
        var requestContext = GraphQlRequestContext.From(context);
        requestContext.RequireAuthenticated();
        var args = context.GetArguments();
        var updateUserDto = UpdateUserDto.FromPrimitives(new Dictionary<string, object?>
        {
            [UsersKeyEnum.USER_UUID_INPUT] = args.GetStringArg(UsersKeyEnum.USER_UUID) ?? "",
            [UsersKeyEnum.USER_NAME_INPUT] = args.GetStringArg(UsersKeyEnum.USER_NAME) ?? "",
            [UsersKeyEnum.USER_EMAIL_INPUT] = args.GetStringArg(UsersKeyEnum.USER_EMAIL) ?? "",
            [UsersKeyEnum.AUTH_USER_ID_INPUT] = requestContext.AuthUserId,
            [UsersKeyEnum.AUTH_USER_UUID_INPUT] = requestContext.AuthUserUuid
        });
        var updateUserResultDto = _service.Invoke(updateUserDto);
        return ValueTask.FromResult<object?>(updateUserResultDto.ToPrimitives());
    }

    public object? Resolve(IResolveFieldContext context) => ResolveAsync(context).GetAwaiter().GetResult();
}
