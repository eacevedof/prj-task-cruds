namespace TaskCSharp.Modules.Tasks.Domain.Enums;

public static class TaskStatusEnum
{
    public const string PENDING = "pending";
    public const string IN_PROGRESS = "in_progress";
    public const string DONE = "done";
    public const string DEFAULT = PENDING;

    public static readonly string[] VALUES = [PENDING, IN_PROGRESS, DONE];
}
