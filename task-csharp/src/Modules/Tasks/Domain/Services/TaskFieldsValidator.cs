using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using TaskCSharp.Modules.Tasks.Domain.Entities;
using TaskCSharp.Modules.Tasks.Domain.Enums;

namespace TaskCSharp.Modules.Tasks.Domain.Services;

/// <summary>
/// Task write validation rules (create and update).
/// Mirrors Java: modules.tasks.domain.services.TaskFieldsValidator
/// </summary>
public sealed class TaskFieldsValidator
{
    public const int TASK_TITLE_MAX_LENGTH = 150;
    public const int TASK_DESCRIPTION_MAX_LENGTH = 2000;
    public const string TARGET_DATE_FORMAT = "yyyy-MM-dd";
    private static readonly Regex DatePattern = new("^\\d{4}-\\d{2}-\\d{2}$", RegexOptions.Compiled);

    public static TaskFieldsValidator GetInstance() => new();

    public List<string> GetErrors(TaskEntity taskEntity)
    {
        var errors = new List<string>();
        var taskTitle = taskEntity.TaskTitle;
        if (taskTitle.Length == 0)
        {
            errors.Add(TasksKeyEnum.TASK_TITLE + ": " + TasksMessageEnum.FIELD_IS_REQUIRED);
        }
        else if (CodePointCount(taskTitle) > TASK_TITLE_MAX_LENGTH)
        {
            errors.Add(TasksKeyEnum.TASK_TITLE + ": " +
                string.Format(CultureInfo.InvariantCulture, TasksMessageEnum.MAX_LENGTH_IS_X, TASK_TITLE_MAX_LENGTH));
        }

        if (!TaskStatusEnum.VALUES.Contains(taskEntity.TaskStatus))
        {
            errors.Add(TasksKeyEnum.TASK_STATUS + ": " +
                string.Format(CultureInfo.InvariantCulture, TasksMessageEnum.ALLOWED_VALUES_ARE_X,
                    string.Join(", ", TaskStatusEnum.VALUES)));
        }

        if (!TaskTypeEnum.VALUES.Contains(taskEntity.TaskType))
        {
            errors.Add(TasksKeyEnum.TASK_TYPE + ": " +
                string.Format(CultureInfo.InvariantCulture, TasksMessageEnum.ALLOWED_VALUES_ARE_X,
                    string.Join(", ", TaskTypeEnum.VALUES)));
        }

        if (!string.IsNullOrEmpty(taskEntity.TargetDate) && !IsValidDate(taskEntity.TargetDate))
        {
            errors.Add(TasksKeyEnum.TARGET_DATE + ": " +
                string.Format(CultureInfo.InvariantCulture, TasksMessageEnum.INVALID_DATE_FORMAT_X, "YYYY-MM-DD"));
        }

        var taskDescription = taskEntity.TaskDescription ?? "";
        if (CodePointCount(taskDescription) > TASK_DESCRIPTION_MAX_LENGTH)
        {
            errors.Add(TasksKeyEnum.TASK_DESCRIPTION + ": " +
                string.Format(CultureInfo.InvariantCulture, TasksMessageEnum.MAX_LENGTH_IS_X, TASK_DESCRIPTION_MAX_LENGTH));
        }
        return errors;
    }

    public static bool IsValidDate(string date)
    {
        if (!DatePattern.IsMatch(date)) return false;
        return DateOnly.TryParseExact(
            date,
            TARGET_DATE_FORMAT,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out _);
    }

    private static int CodePointCount(string text) => text.EnumerateRunes().Count();
}
