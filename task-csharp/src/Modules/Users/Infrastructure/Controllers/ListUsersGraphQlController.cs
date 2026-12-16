using TaskCSharp.Modules.Users.Domain.Enums;
using GraphQL;
using GraphQL.Resolvers;
using TaskCSharp.Modules.Shared.GraphQl;
using TaskCSharp.Modules.Users.Application.ListUsers;

namespace TaskCSharp.Modules.Users.Infrastructure.Controllers;

public sealed class ListUsersGraphQlController : IFieldResolver
{
    private readonly ListUsersService _service;

    public ListUsersGraphQlController(ListUsersService service) => _service = service;

    public ValueTask<object?> ResolveAsync(IResolveFieldContext context)
    {
        var requestContext = GraphQlRequestContext.From(context);
        requestContext.RequireAuthenticated();
        var listUsersDto = ListUsersDto.FromPrimitives(new Dictionary<string, object?>
        {
            [UsersKeyEnum.AUTH_USER_ID_INPUT] = requestContext.AuthUserId,
            [UsersKeyEnum.AUTH_USER_UUID_INPUT] = requestContext.AuthUserUuid
        });
        var listUsersResultDtos = _service.Invoke(listUsersDto);
        return ValueTask.FromResult<object?>(listUsersResultDtos.Select(r => r.ToPrimitives()).ToList());
    }

    public object? Resolve(IResolveFieldContext context) => ResolveAsync(context).GetAwaiter().GetResult();
}
