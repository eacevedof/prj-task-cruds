using TaskCSharp.Core.Domain.Rules;

namespace TaskCSharp.Modules.Shared.GraphQl;

public sealed class GraphQlUnauthorizedException : AppException
{
    public GraphQlUnauthorizedException()
        : base(
            GraphQlErrorCodeEnum.CODE_UNAUTHORIZED,
            GraphQlMessageEnum.MISSING_OR_INVALID_API_TOKEN,
            true)
    {
    }
}
