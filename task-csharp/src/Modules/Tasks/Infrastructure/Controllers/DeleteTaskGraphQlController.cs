using GraphQL;
using GraphQL.Resolvers;
using TaskCSharp.Modules.Shared.GraphQl;
using TaskCSharp.Modules.Tasks.Application.DeleteTask;
using TaskCSharp.Modules.Tasks.Domain.Enums;

namespace TaskCSharp.Modules.Tasks.Infrastructure.Controllers;

public sealed class DeleteTaskGraphQlController : IFieldResolver
{
    private readonly DeleteTaskService _service;

    public DeleteTaskGraphQlController(DeleteTaskService service) => _service = service;

    public ValueTask<object?> ResolveAsync(IResolveFieldContext context)
    {
        var requestContext = GraphQlRequestContext.From(context);
        requestContext.RequireAuthenticated();
        var args = context.GetArguments();
        var deleteTaskDto = DeleteTaskDto.FromPrimitives(new Dictionary<string, object?>
        {
            [TasksKeyEnum.TASK_UUID_INPUT] = args.GetStringArg(TasksKeyEnum.TASK_UUID) ?? "",
            [TasksKeyEnum.AUTH_USER_ID_INPUT] = requestContext.AuthUserId,
            [TasksKeyEnum.AUTH_USER_UUID_INPUT] = requestContext.AuthUserUuid
        });
        var deleteTaskResultDto = _service.Invoke(deleteTaskDto);
        return ValueTask.FromResult<object?>(deleteTaskResultDto.ToPrimitives());
    }

    public object? Resolve(IResolveFieldContext context) => ResolveAsync(context).GetAwaiter().GetResult();
}
