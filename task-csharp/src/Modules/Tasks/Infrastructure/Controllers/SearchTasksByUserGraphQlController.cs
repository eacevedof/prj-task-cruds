using GraphQL;
using GraphQL.Resolvers;
using TaskCSharp.Modules.Shared.GraphQl;
using TaskCSharp.Modules.Tasks.Application.SearchTasks;
using TaskCSharp.Modules.Tasks.Domain.Enums;

namespace TaskCSharp.Modules.Tasks.Infrastructure.Controllers;

/// <summary>Resolver for User.tasks (paginated and filtered tasks of the User parent).</summary>
public sealed class SearchTasksByUserGraphQlController : IFieldResolver
{
    private readonly SearchTasksService _service;

    public SearchTasksByUserGraphQlController(SearchTasksService service) => _service = service;

    public ValueTask<object?> ResolveAsync(IResolveFieldContext context)
    {
        var requestContext = GraphQlRequestContext.From(context);
        requestContext.RequireAuthenticated();

        var userUuid = "";
        if (context.Source is IDictionary<string, object?> parent &&
            parent.TryGetValue(TasksKeyEnum.USER_UUID, out var value) && value is string s)
        {
            userUuid = s;
        }

        var args = context.GetArguments();
        var filter = args.GetObjectArg(TasksKeyEnum.FILTER);
        var searchTasksDto = SearchTasksDto.FromPrimitives(new Dictionary<string, object?>
        {
            [TasksKeyEnum.PAGE_INPUT] = (long)args.GetIntArg(TasksKeyEnum.PAGE, 1),
            [TasksKeyEnum.PAGE_SIZE_INPUT] = (long)args.GetIntArg(TasksKeyEnum.PAGE_SIZE, 20),
            [TasksKeyEnum.TASK_TEXT_INPUT] = filter.GetStringArg(TasksKeyEnum.TASK_TEXT) ?? "",
            [TasksKeyEnum.TASK_STATUS_INPUT] = filter.GetStringArg(TasksKeyEnum.TASK_STATUS) ?? "",
            [TasksKeyEnum.TASK_TYPE_INPUT] = filter.GetStringArg(TasksKeyEnum.TASK_TYPE) ?? "",
            [TasksKeyEnum.TARGET_DATE_FROM_INPUT] = filter.GetStringArg(TasksKeyEnum.TARGET_DATE_FROM) ?? "",
            [TasksKeyEnum.TARGET_DATE_TO_INPUT] = filter.GetStringArg(TasksKeyEnum.TARGET_DATE_TO) ?? "",
            [TasksKeyEnum.USER_UUID_INPUT] = userUuid,
            [TasksKeyEnum.AUTH_USER_ID_INPUT] = requestContext.AuthUserId,
            [TasksKeyEnum.AUTH_USER_UUID_INPUT] = requestContext.AuthUserUuid
        });
        var searchTasksResultDto = _service.Invoke(searchTasksDto);
        return ValueTask.FromResult<object?>(searchTasksResultDto.ToPrimitives());
    }

    public object? Resolve(IResolveFieldContext context) => ResolveAsync(context).GetAwaiter().GetResult();
}
