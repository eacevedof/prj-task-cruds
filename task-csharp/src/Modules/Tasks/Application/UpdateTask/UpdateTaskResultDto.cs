using System.Collections.Generic;
using System.Globalization;
using TaskCSharp.Core.Domain.Enums;
using TaskCSharp.Modules.Tasks.Domain.Enums;

namespace TaskCSharp.Modules.Tasks.Application.UpdateTask;

public sealed class UpdateTaskResultDto
{
    public long Id { get; private set; }
    public string TaskUuid { get; private set; } = "";
    public string UserUuid { get; private set; } = "";
    public string TaskTitle { get; private set; } = "";
    public string TaskStatus { get; private set; } = "";
    public string TaskType { get; private set; } = "";
    public string? TargetDate { get; private set; }
    public string? TaskDescription { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    private UpdateTaskResultDto() { }

    public static UpdateTaskResultDto FromPrimitives(IDictionary<string, object?> primitives)
    {
        var resultDto = new UpdateTaskResultDto();
        resultDto.Id = GetLong(primitives, TasksKeyEnum.TASK_ID);
        resultDto.TaskUuid = GetString(primitives, TasksKeyEnum.TASK_UUID);
        resultDto.UserUuid = GetString(primitives, TasksKeyEnum.USER_UUID);
        resultDto.TaskTitle = GetString(primitives, TasksKeyEnum.TASK_TITLE);
        resultDto.TaskStatus = GetString(primitives, TasksKeyEnum.TASK_STATUS);
        resultDto.TaskType = GetString(primitives, TasksKeyEnum.TASK_TYPE);
        resultDto.TargetDate = GetNullableString(primitives, TasksKeyEnum.TARGET_DATE);
        resultDto.TaskDescription = GetNullableString(primitives, TasksKeyEnum.TASK_DESCRIPTION);
        resultDto.CreatedAt = GetDateTime(primitives, TasksKeyEnum.CREATED_AT);
        resultDto.UpdatedAt = GetDateTime(primitives, TasksKeyEnum.UPDATED_AT);
        return resultDto;
    }

    public IDictionary<string, object?> ToPrimitives() => new Dictionary<string, object?>
    {
        [TasksKeyEnum.TASK_ID] = Id,
        [TasksKeyEnum.TASK_UUID] = TaskUuid,
        [TasksKeyEnum.USER_UUID] = UserUuid,
        [TasksKeyEnum.TASK_TITLE] = TaskTitle,
        [TasksKeyEnum.TASK_STATUS] = TaskStatus,
        [TasksKeyEnum.TASK_TYPE] = TaskType,
        [TasksKeyEnum.TARGET_DATE] = string.IsNullOrEmpty(TargetDate) ? null : TargetDate,
        [TasksKeyEnum.TASK_DESCRIPTION] = string.IsNullOrEmpty(TaskDescription) ? null : TaskDescription,
        [TasksKeyEnum.CREATED_AT] = CreatedAt.ToString(DateFormatEnum.DATE_TIME),
        [TasksKeyEnum.UPDATED_AT] = UpdatedAt.ToString(DateFormatEnum.DATE_TIME)
    };

    private static string GetString(IDictionary<string, object?> primitives, string key) =>
        primitives.TryGetValue(key, out var value) && value is string stringValue ? stringValue.Trim() : "";

    private static string? GetNullableString(IDictionary<string, object?> primitives, string key) =>
        primitives.TryGetValue(key, out var value) && value is string stringValue && stringValue.Trim().Length > 0
            ? stringValue.Trim()
            : null;

    private static long GetLong(IDictionary<string, object?> primitives, string key) =>
        primitives.TryGetValue(key, out var value) && value is long longValue ? longValue : 0;

    private static DateTime GetDateTime(IDictionary<string, object?> primitives, string key)
    {
        if (primitives.TryGetValue(key, out var value) && value is DateTime dateTimeValue)
            return dateTimeValue;
        return primitives.TryGetValue(key, out value) && value is string stringValue
            ? DateTime.ParseExact(stringValue, DateFormatEnum.DATE_TIME, CultureInfo.InvariantCulture)
            : DateTime.MinValue;
    }
}