using TaskCSharp.Core.Domain.Enums;
using System.Collections.Generic;
using TaskCSharp.Modules.Tasks.Domain.Enums;

namespace TaskCSharp.Modules.Tasks.Domain.Entities;

/// <summary>
/// Task entity with domain logic.
/// Mirrors PHP: TaskEntity
/// </summary>
public sealed class TaskEntity
{
    public const string TASK_UUID_PREFIX = "task-";

    public long Id { get; internal set; }
    public long UserId { get; internal set; }
    public string UserUuid { get; internal set; } = "";
    public string TaskUuid { get; internal set; } = "";
    public string TaskTitle { get; internal set; } = "";
    public string TaskStatus { get; internal set; } = "";
    public string TaskType { get; internal set; } = "";
    public string? TargetDate { get; internal set; }
    public string? TaskDescription { get; internal set; }
    public DateTime CreatedAt { get; internal set; }
    public DateTime UpdatedAt { get; internal set; }

    internal TaskEntity() { }

    public static TaskEntity Create(
        long userId,
        string title,
        string status = TaskStatusEnum.DEFAULT,
        string type = TaskTypeEnum.DEFAULT,
        string? targetDate = null,
        string? description = null)
    {
        var now = DateTime.UtcNow;
        return new TaskEntity
        {
            UserId = userId,
            TaskUuid = TASK_UUID_PREFIX + Guid.NewGuid().ToString("N")[..27],
            TaskTitle = title,
            TaskStatus = status,
            TaskType = type,
            TargetDate = targetDate,
            TaskDescription = description,
            CreatedAt = now,
            UpdatedAt = now
        };
    }

    public void Update(string? title, string? status, string? type, string? targetDate, string? description)
    {
        if (title != null) TaskTitle = title;
        if (status != null) TaskStatus = status;
        if (type != null) TaskType = type;
        if (targetDate != null) TargetDate = targetDate;
        if (description != null) TaskDescription = description;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Replace(string title, string status, string type, string? targetDate, string? description)
    {
        TaskTitle = title;
        TaskStatus = status;
        TaskType = type;
        TargetDate = targetDate;
        TaskDescription = description;
        UpdatedAt = DateTime.UtcNow;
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
}
