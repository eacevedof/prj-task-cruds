using TaskCSharp.Modules.Tasks.Domain.Enums;
using GraphQL;
using GraphQL.Resolvers;
using TaskCSharp.Modules.Shared.GraphQl;
using TaskCSharp.Modules.Tasks.Application.CreateTask;

namespace TaskCSharp.Modules.Tasks.Infrastructure.Controllers;

public sealed class CreateTaskGraphQlController : IFieldResolver
{
    private readonly CreateTaskService _service;

    public CreateTaskGraphQlController(CreateTaskService service) => _service = service;

    public ValueTask<object?> ResolveAsync(IResolveFieldContext context)
    {
        var requestContext = GraphQlRequestContext.From(context);
        requestContext.RequireAuthenticated();
        var args = context.GetArguments();
        var createTaskDto = CreateTaskDto.FromPrimitives(new Dictionary<string, object?>
        {
            [TasksKeyEnum.TASK_TITLE_INPUT] = args.GetStringArg(TasksKeyEnum.TASK_TITLE) ?? "",
            [TasksKeyEnum.TASK_STATUS_INPUT] = args.GetStringArg(TasksKeyEnum.TASK_STATUS),
            [TasksKeyEnum.TASK_TYPE_INPUT] = args.GetStringArg(TasksKeyEnum.TASK_TYPE),
            [TasksKeyEnum.TARGET_DATE_INPUT] = args.GetStringArg(TasksKeyEnum.TARGET_DATE),
            [TasksKeyEnum.TASK_DESCRIPTION_INPUT] = args.GetStringArg(TasksKeyEnum.TASK_DESCRIPTION),
            [TasksKeyEnum.AUTH_USER_ID_INPUT] = requestContext.AuthUserId,
            [TasksKeyEnum.AUTH_USER_UUID_INPUT] = requestContext.AuthUserUuid
        });
        var createTaskResultDto = _service.Invoke(createTaskDto);
        return ValueTask.FromResult<object?>(createTaskResultDto.ToPrimitives());
    }

    public object? Resolve(IResolveFieldContext context) => ResolveAsync(context).GetAwaiter().GetResult();
}
