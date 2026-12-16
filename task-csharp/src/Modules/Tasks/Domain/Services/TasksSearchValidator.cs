using System.Collections.Generic;
using System.Globalization;
using TaskCSharp.Modules.Tasks.Domain.Enums;

namespace TaskCSharp.Modules.Tasks.Domain.Services;

/// <summary>
/// Paginated task search validation rules.
/// Mirrors Java: modules.tasks.domain.services.TasksSearchValidator
/// </summary>
public sealed class TasksSearchValidator
{
    public const int PAGE_MIN = 1;
    public const int PAGE_SIZE_MIN = 1;
    public const int PAGE_SIZE_MAX = 100;
    public const int PAGE_SIZE_DEFAULT = 20;
    public const string TARGET_DATE_FORMAT = "YYYY-MM-DD";

    public static TasksSearchValidator GetInstance() => new();

    public List<string> GetErrors(
        string taskStatus,
        string taskType,
        string targetDateFrom,
        string targetDateTo,
        int page,
        int pageSize)
    {
        var errors = new List<string>();
        if (taskStatus.Length > 0 && !TaskStatusEnum.VALUES.Contains(taskStatus))
        {
            errors.Add(TasksKeyEnum.TASK_STATUS + ": " +
                string.Format(CultureInfo.InvariantCulture, TasksMessageEnum.ALLOWED_VALUES_ARE_X,
                    string.Join(", ", TaskStatusEnum.VALUES)));
        }
        if (taskType.Length > 0 && !TaskTypeEnum.VALUES.Contains(taskType))
        {
            errors.Add(TasksKeyEnum.TASK_TYPE + ": " +
                string.Format(CultureInfo.InvariantCulture, TasksMessageEnum.ALLOWED_VALUES_ARE_X,
                    string.Join(", ", TaskTypeEnum.VALUES)));
        }

        var isTargetDateFromValid = targetDateFrom.Length == 0 || TaskFieldsValidator.IsValidDate(targetDateFrom);
        if (!isTargetDateFromValid)
        {
            errors.Add(TasksKeyEnum.TARGET_DATE_FROM + ": " +
                string.Format(CultureInfo.InvariantCulture, TasksMessageEnum.INVALID_DATE_FORMAT_X, TARGET_DATE_FORMAT));
        }
        var isTargetDateToValid = targetDateTo.Length == 0 || TaskFieldsValidator.IsValidDate(targetDateTo);
        if (!isTargetDateToValid)
        {
            errors.Add(TasksKeyEnum.TARGET_DATE_TO + ": " +
                string.Format(CultureInfo.InvariantCulture, TasksMessageEnum.INVALID_DATE_FORMAT_X, TARGET_DATE_FORMAT));
        }
        if (targetDateFrom.Length > 0 && targetDateTo.Length > 0 &&
            isTargetDateFromValid && isTargetDateToValid &&
            string.CompareOrdinal(targetDateTo, targetDateFrom) < 0)
        {
            errors.Add(TasksKeyEnum.TARGET_DATE_TO + ": " + TasksMessageEnum.DATE_TO_BEFORE_DATE_FROM);
        }

        if (page < PAGE_MIN)
        {
            errors.Add(TasksKeyEnum.PAGE + ": " +
                string.Format(CultureInfo.InvariantCulture, TasksMessageEnum.MIN_VALUE_IS_X, PAGE_MIN));
        }
        if (pageSize < PAGE_SIZE_MIN || pageSize > PAGE_SIZE_MAX)
        {
            errors.Add(TasksKeyEnum.PAGE_SIZE + ": " +
                string.Format(CultureInfo.InvariantCulture, TasksMessageEnum.VALUE_BETWEEN_X_AND_X,
                    PAGE_SIZE_MIN, PAGE_SIZE_MAX));
        }
        return errors;
    }
}
