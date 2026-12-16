using TaskCSharp.Modules.Tasks.Domain.Enums;
using GraphQL;
using GraphQL.Resolvers;
using TaskCSharp.Modules.Shared.GraphQl;
using TaskCSharp.Modules.Tasks.Application.UpdateTask;

namespace TaskCSharp.Modules.Tasks.Infrastructure.Controllers;

public sealed class UpdateTaskGraphQlController : IFieldResolver
{
    private readonly UpdateTaskService _service;

    public UpdateTaskGraphQlController(UpdateTaskService service) => _service = service;

    public ValueTask<object?> ResolveAsync(IResolveFieldContext context)
    {
        var requestContext = GraphQlRequestContext.From(context);
        requestContext.RequireAuthenticated();
        var args = context.GetArguments();
        var updateTaskDto = UpdateTaskDto.FromPrimitives(new Dictionary<string, object?>
        {
            [TasksKeyEnum.TASK_UUID_INPUT] = args.GetStringArg(TasksKeyEnum.TASK_UUID) ?? "",
            [TasksKeyEnum.TASK_TITLE_INPUT] = args.GetStringArg(TasksKeyEnum.TASK_TITLE) ?? "",
            [TasksKeyEnum.TASK_STATUS_INPUT] = args.GetStringArg(TasksKeyEnum.TASK_STATUS),
            [TasksKeyEnum.TASK_TYPE_INPUT] = args.GetStringArg(TasksKeyEnum.TASK_TYPE),
            [TasksKeyEnum.TARGET_DATE_INPUT] = args.GetStringArg(TasksKeyEnum.TARGET_DATE),
            [TasksKeyEnum.TASK_DESCRIPTION_INPUT] = args.GetStringArg(TasksKeyEnum.TASK_DESCRIPTION),
            [TasksKeyEnum.AUTH_USER_ID_INPUT] = requestContext.AuthUserId,
            [TasksKeyEnum.AUTH_USER_UUID_INPUT] = requestContext.AuthUserUuid
        });
        var updateTaskResultDto = _service.Invoke(updateTaskDto);
        return ValueTask.FromResult<object?>(updateTaskResultDto.ToPrimitives());
    }

    public object? Resolve(IResolveFieldContext context) => ResolveAsync(context).GetAwaiter().GetResult();
}
