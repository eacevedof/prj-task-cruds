using GraphQL;
using GraphQL.Resolvers;
using TaskCSharp.Modules.Shared.GraphQl;
using TaskCSharp.Modules.Users.Application.GetUser;
using TaskCSharp.Modules.Users.Domain.Enums;

namespace TaskCSharp.Modules.Users.Infrastructure.Controllers;

public sealed class GetUserGraphQlController : IFieldResolver
{
    private readonly GetUserService _service;

    public GetUserGraphQlController(GetUserService service) => _service = service;

    public ValueTask<object?> ResolveAsync(IResolveFieldContext context)
    {
        var requestContext = GraphQlRequestContext.From(context);
        requestContext.RequireAuthenticated();
        var args = context.GetArguments();
        var getUserDto = GetUserDto.FromPrimitives(new Dictionary<string, object?>
        {
            [UsersKeyEnum.USER_UUID_INPUT] = args.GetStringArg(UsersKeyEnum.USER_UUID) ?? "",
            [UsersKeyEnum.AUTH_USER_ID_INPUT] = requestContext.AuthUserId,
            [UsersKeyEnum.AUTH_USER_UUID_INPUT] = requestContext.AuthUserUuid
        });
        var getUserResultDto = _service.Invoke(getUserDto);
        return ValueTask.FromResult<object?>(getUserResultDto.ToPrimitives());
    }

    public object? Resolve(IResolveFieldContext context) => ResolveAsync(context).GetAwaiter().GetResult();
}
