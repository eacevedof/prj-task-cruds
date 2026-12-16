using TaskCSharp.Modules.Tasks.Domain.Enums;
using System.Collections.Generic;

namespace TaskCSharp.Modules.Tasks.Application.DeleteTask;

/// <summary>
/// DeleteTask DTO.
/// Mirrors PHP: DeleteTaskDto
/// </summary>
public sealed class DeleteTaskDto
{
    private DeleteTaskDto() { }
    public string TaskUuid { get; private set; } = "";
    public long AuthUserId { get; private set; }
    public string? AuthUserUuid { get; private set; }

    public static DeleteTaskDto FromPrimitives(IDictionary<string, object?> primitives)
    {
        var deleteTaskDto = new DeleteTaskDto();
        deleteTaskDto.TaskUuid = GetTrimmedString(primitives, TasksKeyEnum.TASK_UUID_INPUT) ?? "";
        deleteTaskDto.AuthUserId = GetLong(primitives, TasksKeyEnum.AUTH_USER_ID_INPUT);
        deleteTaskDto.AuthUserUuid = GetString(primitives, TasksKeyEnum.AUTH_USER_UUID_INPUT);
        return deleteTaskDto;
    }

    public IDictionary<string, object?> ToPrimitives() => new Dictionary<string, object?>
    {
        [TasksKeyEnum.TASK_UUID_INPUT] = TaskUuid,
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