namespace TaskCSharp.Modules.Tasks.Domain.Enums;

public static class TaskTypeEnum
{
    public const string PERSONAL = "personal";
    public const string WORK = "work";
    public const string OTHER = "other";
    public const string DEFAULT = PERSONAL;

    public static readonly string[] VALUES = [PERSONAL, WORK, OTHER];
}
