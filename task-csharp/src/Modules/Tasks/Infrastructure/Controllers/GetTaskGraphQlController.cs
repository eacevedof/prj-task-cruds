using GraphQL;
using GraphQL.Resolvers;
using TaskCSharp.Modules.Shared.GraphQl;
using TaskCSharp.Modules.Tasks.Application.GetTask;
using TaskCSharp.Modules.Tasks.Domain.Enums;

namespace TaskCSharp.Modules.Tasks.Infrastructure.Controllers;

/// <summary>Resolver for Query.task (single task by uuid, owned by the authenticated user).</summary>
public sealed class GetTaskGraphQlController : IFieldResolver
{
    private readonly GetTaskService _service;

    public GetTaskGraphQlController(GetTaskService service) => _service = service;

    public ValueTask<object?> ResolveAsync(IResolveFieldContext context)
    {
        var requestContext = GraphQlRequestContext.From(context);
        requestContext.RequireAuthenticated();
        var args = context.GetArguments();
        var getTaskDto = GetTaskDto.FromPrimitives(new Dictionary<string, object?>
        {
            [TasksKeyEnum.TASK_UUID_INPUT] = args.GetStringArg(TasksKeyEnum.TASK_UUID) ?? "",
            [TasksKeyEnum.AUTH_USER_ID_INPUT] = requestContext.AuthUserId,
            [TasksKeyEnum.AUTH_USER_UUID_INPUT] = requestContext.AuthUserUuid
        });
        var getTaskResultDto = _service.Invoke(getTaskDto);
        return ValueTask.FromResult<object?>(getTaskResultDto.ToPrimitives());
    }

    public object? Resolve(IResolveFieldContext context) => ResolveAsync(context).GetAwaiter().GetResult();
}
