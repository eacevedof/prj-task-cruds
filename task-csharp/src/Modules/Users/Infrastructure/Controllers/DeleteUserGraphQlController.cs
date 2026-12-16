using GraphQL;
using GraphQL.Resolvers;
using TaskCSharp.Modules.Shared.GraphQl;
using TaskCSharp.Modules.Users.Application.DeleteUser;
using TaskCSharp.Modules.Users.Domain.Enums;

namespace TaskCSharp.Modules.Users.Infrastructure.Controllers;

public sealed class DeleteUserGraphQlController : IFieldResolver
{
    private readonly DeleteUserService _service;

    public DeleteUserGraphQlController(DeleteUserService service) => _service = service;

    public ValueTask<object?> ResolveAsync(IResolveFieldContext context)
    {
        var requestContext = GraphQlRequestContext.From(context);
        requestContext.RequireAuthenticated();
        var args = context.GetArguments();
        var deleteUserDto = DeleteUserDto.FromPrimitives(new Dictionary<string, object?>
        {
            [UsersKeyEnum.USER_UUID_INPUT] = args.GetStringArg(UsersKeyEnum.USER_UUID) ?? "",
            [UsersKeyEnum.AUTH_USER_ID_INPUT] = requestContext.AuthUserId,
            [UsersKeyEnum.AUTH_USER_UUID_INPUT] = requestContext.AuthUserUuid
        });
        var deleteUserResultDto = _service.Invoke(deleteUserDto);
        return ValueTask.FromResult<object?>(deleteUserResultDto.ToPrimitives());
    }

    public object? Resolve(IResolveFieldContext context) => ResolveAsync(context).GetAwaiter().GetResult();
}
