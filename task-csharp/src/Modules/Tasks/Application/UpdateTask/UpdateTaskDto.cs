using TaskCSharp.Modules.Tasks.Domain.Enums;
using System.Collections.Generic;

namespace TaskCSharp.Modules.Tasks.Application.UpdateTask;

/// <summary>
/// UpdateTask DTO.
/// Mirrors PHP: UpdateTaskDto
/// </summary>
public sealed class UpdateTaskDto
{
    private UpdateTaskDto() { }
    public string TaskUuid { get; private set; } = "";
    public string? TaskTitle { get; private set; }
    public string? TaskStatus { get; private set; }
    public string? TaskType { get; private set; }
    public string? TargetDate { get; private set; }
    public string? TaskDescription { get; private set; }
    public long AuthUserId { get; private set; }
    public string? AuthUserUuid { get; private set; }

    public static UpdateTaskDto FromPrimitives(IDictionary<string, object?> primitives)
    {
        var updateTaskDto = new UpdateTaskDto();
        updateTaskDto.TaskUuid = GetTrimmedString(primitives, TasksKeyEnum.TASK_UUID_INPUT) ?? "";
        updateTaskDto.TaskTitle = GetTrimmedString(primitives, TasksKeyEnum.TASK_TITLE_INPUT);
        updateTaskDto.TaskStatus = GetTrimmedString(primitives, TasksKeyEnum.TASK_STATUS_INPUT);
        updateTaskDto.TaskType = GetTrimmedString(primitives, TasksKeyEnum.TASK_TYPE_INPUT);
        updateTaskDto.TargetDate = GetTrimmedString(primitives, TasksKeyEnum.TARGET_DATE_INPUT);
        updateTaskDto.TaskDescription = GetTrimmedString(primitives, TasksKeyEnum.TASK_DESCRIPTION_INPUT);
        updateTaskDto.AuthUserId = GetLong(primitives, TasksKeyEnum.AUTH_USER_ID_INPUT);
        updateTaskDto.AuthUserUuid = GetString(primitives, TasksKeyEnum.AUTH_USER_UUID_INPUT);
        return updateTaskDto;
    }

    public IDictionary<string, object?> ToPrimitives() => new Dictionary<string, object?>
    {
        [TasksKeyEnum.TASK_UUID_INPUT] = TaskUuid,
        [TasksKeyEnum.TASK_TITLE_INPUT] = TaskTitle,
        [TasksKeyEnum.TASK_STATUS_INPUT] = TaskStatus,
        [TasksKeyEnum.TASK_TYPE_INPUT] = TaskType,
        [TasksKeyEnum.TARGET_DATE_INPUT] = TargetDate,
        [TasksKeyEnum.TASK_DESCRIPTION_INPUT] = TaskDescription,
        [TasksKeyEnum.AUTH_USER_ID_INPUT] = AuthUserId,
        [TasksKeyEnum.AUTH_USER_UUID_INPUT] = AuthUserUuid
    };

    private static string? GetTrimmedString(IDictionary<string, object?> dict, string key) =>
        dict.TryGetValue(key, out var val) && val is string s ? s.Trim() : null;

    private static long GetLong(IDictionary<string, object?> dict, string key) =>
        dict.TryGetValue(key, out var val) && val is long l ? l : 0;

    private static string? GetString(IDictionary<string, object?> dict, string key) =>
        dict.TryGetValue(key, out var val) && val is string s ? s : null;
}