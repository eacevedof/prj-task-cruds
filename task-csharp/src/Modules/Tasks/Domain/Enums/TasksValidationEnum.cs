namespace TaskCSharp.Modules.Tasks.Domain.Enums;

/// <summary>
/// Validation rules and pagination defaults for tasks.
/// </summary>
public static class TasksValidationEnum
{
    public const int TASK_TITLE_MAX_LENGTH = 150;
    public const int TASK_DESCRIPTION_MAX_LENGTH = 2000;
    public const int PAGE_MIN = 1;
    public const int PAGE_SIZE_MIN = 1;
    public const int PAGE_SIZE_MAX = 100;
    public const int PAGE_SIZE_DEFAULT = 20;
    public const string TARGET_DATE_FORMAT = "yyyy-MM-dd";
    public const string TARGET_DATE_REGEX = @"^\d{4}-\d{2}-\d{2}$";
}
