using System.Collections.Generic;
using TaskCSharp.Modules.Shared.Application;
using TaskCSharp.Modules.Tasks.Domain.Enums;

namespace TaskCSharp.Modules.Tasks.Application.DeleteTask;

public sealed class DeleteTaskResultDto
{
    public string TaskUuid { get; private set; } = "";
    public int Affected { get; private set; }

    private DeleteTaskResultDto() { }

    public static DeleteTaskResultDto FromPrimitives(IDictionary<string, object?> primitives)
    {
        var resultDto = new DeleteTaskResultDto();
        resultDto.TaskUuid = Primitives.GetTrimmedString(
            primitives.TryGetValue(TasksKeyEnum.TASK_UUID, out var uuidValue) ? uuidValue : null);
        resultDto.Affected = Primitives.GetInt(
            primitives.TryGetValue(TasksKeyEnum.AFFECTED, out var affectedValue) ? affectedValue : null);
        return resultDto;
    }

    public IDictionary<string, object?> ToPrimitives() => new Dictionary<string, object?>
    {
        [TasksKeyEnum.TASK_UUID] = TaskUuid,
        [TasksKeyEnum.AFFECTED] = Affected
    };
}
