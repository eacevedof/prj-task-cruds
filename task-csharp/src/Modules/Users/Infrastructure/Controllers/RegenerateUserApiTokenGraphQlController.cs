using GraphQL;
using GraphQL.Resolvers;
using TaskCSharp.Modules.Shared.GraphQl;
using TaskCSharp.Modules.Users.Application.RegenerateUserApiToken;
using TaskCSharp.Modules.Users.Domain.Enums;

namespace TaskCSharp.Modules.Users.Infrastructure.Controllers;

public sealed class RegenerateUserApiTokenGraphQlController : IFieldResolver
{
    private readonly RegenerateUserApiTokenService _service;

    public RegenerateUserApiTokenGraphQlController(RegenerateUserApiTokenService service) => _service = service;

    public ValueTask<object?> ResolveAsync(IResolveFieldContext context)
    {
        var requestContext = GraphQlRequestContext.From(context);
        requestContext.RequireAuthenticated();
        var args = context.GetArguments();
        var regenerateUserApiTokenDto = RegenerateUserApiTokenDto.FromPrimitives(new Dictionary<string, object?>
        {
            [UsersKeyEnum.USER_UUID_INPUT] = args.GetStringArg(UsersKeyEnum.USER_UUID) ?? "",
            [UsersKeyEnum.AUTH_USER_ID_INPUT] = requestContext.AuthUserId,
            [UsersKeyEnum.AUTH_USER_UUID_INPUT] = requestContext.AuthUserUuid
        });
        var regenerateUserApiTokenResultDto = _service.Invoke(regenerateUserApiTokenDto);
        return ValueTask.FromResult<object?>(regenerateUserApiTokenResultDto.ToPrimitives());
    }

    public object? Resolve(IResolveFieldContext context) => ResolveAsync(context).GetAwaiter().GetResult();
}
