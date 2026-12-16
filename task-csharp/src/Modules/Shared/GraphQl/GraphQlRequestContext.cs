using GraphQL;

namespace TaskCSharp.Modules.Shared.GraphQl;

/// <summary>
/// Per-request authentication data available to every GraphQL resolver.
/// </summary>
public sealed class GraphQlRequestContext
{
    public long AuthUserId { get; set; }
    public string AuthUserUuid { get; set; } = "";

    public static GraphQlRequestContext From(IResolveFieldContext resolveFieldContext)
        => resolveFieldContext.RootValue as GraphQlRequestContext ?? new GraphQlRequestContext();

    public void RequireAuthenticated()
    {
        if (AuthUserId < 1)
            throw new GraphQlUnauthorizedException();
    }
}
