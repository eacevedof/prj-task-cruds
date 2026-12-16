using System.Collections.Generic;
using TaskCSharp.Modules.Shared.Application;
using TaskCSharp.Modules.Tasks.Domain.Enums;
using TaskCSharp.Modules.Tasks.Domain.Services;

namespace TaskCSharp.Modules.Tasks.Application.SearchTasks;

public sealed class SearchTasksDto : AbstractInputDto
{
    public long AuthUserId { get; private set; }
    public string AuthUserUuid { get; private set; } = "";
    public string UserUuid { get; private set; } = "";
    public string TaskText { get; private set; } = "";
    public string TaskStatus { get; private set; } = "";
    public string TaskType { get; private set; } = "";
    public string TargetDateFrom { get; private set; } = "";
    public string TargetDateTo { get; private set; } = "";
    public int Page { get; private set; } = TasksSearchValidator.PAGE_MIN;
    public int PageSize { get; private set; } = TasksSearchValidator.PAGE_SIZE_DEFAULT;

    private SearchTasksDto(IDictionary<string, object?> primitives) : base(primitives)
    {
        AuthUserId = Primitives.GetLong(
            primitives.TryGetValue(TasksKeyEnum.AUTH_USER_ID_INPUT, out var authUserIdValue) ? authUserIdValue : null);
        AuthUserUuid = Primitives.GetTrimmedString(
            primitives.TryGetValue(TasksKeyEnum.AUTH_USER_UUID_INPUT, out var authUserUuidValue) ? authUserUuidValue : null);
        UserUuid = Primitives.GetTrimmedString(
            primitives.TryGetValue(TasksKeyEnum.USER_UUID_INPUT, out var userUuidValue) ? userUuidValue : null);
        TaskText = Primitives.GetTrimmedString(
            primitives.TryGetValue(TasksKeyEnum.TASK_TEXT_INPUT, out var taskTextValue) ? taskTextValue : null);
        TaskStatus = Primitives.GetTrimmedString(
            primitives.TryGetValue(TasksKeyEnum.TASK_STATUS_INPUT, out var taskStatusValue) ? taskStatusValue : null);
        TaskType = Primitives.GetTrimmedString(
            primitives.TryGetValue(TasksKeyEnum.TASK_TYPE_INPUT, out var taskTypeValue) ? taskTypeValue : null);
        TargetDateFrom = Primitives.GetTrimmedString(
            primitives.TryGetValue(TasksKeyEnum.TARGET_DATE_FROM_INPUT, out var targetDateFromValue) ? targetDateFromValue : null);
        TargetDateTo = Primitives.GetTrimmedString(
            primitives.TryGetValue(TasksKeyEnum.TARGET_DATE_TO_INPUT, out var targetDateToValue) ? targetDateToValue : null);
        Page = Primitives.GetInt(Primitives.GetValueOrDefault(primitives, TasksKeyEnum.PAGE_INPUT, TasksSearchValidator.PAGE_MIN));
        PageSize = Primitives.GetInt(Primitives.GetValueOrDefault(primitives, TasksKeyEnum.PAGE_SIZE_INPUT, TasksSearchValidator.PAGE_SIZE_DEFAULT));
    }

    public static SearchTasksDto FromPrimitives(IDictionary<string, object?> primitives) => new(primitives);
}
