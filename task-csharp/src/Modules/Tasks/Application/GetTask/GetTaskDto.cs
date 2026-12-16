using System.Collections.Generic;
using TaskCSharp.Modules.Shared.Application;
using TaskCSharp.Modules.Tasks.Domain.Enums;

namespace TaskCSharp.Modules.Tasks.Application.GetTask;

public sealed class GetTaskDto : AbstractInputDto
{
    public string TaskUuid { get; private set; } = "";
    public long AuthUserId { get; private set; }
    public string AuthUserUuid { get; private set; } = "";

    private GetTaskDto(IDictionary<string, object?> primitives) : base(primitives)
    {
        TaskUuid = Primitives.GetTrimmedString(
            primitives.TryGetValue(TasksKeyEnum.TASK_UUID_INPUT, out var taskUuidValue) ? taskUuidValue : null);
        AuthUserId = Primitives.GetLong(
            primitives.TryGetValue(TasksKeyEnum.AUTH_USER_ID_INPUT, out var authUserIdValue) ? authUserIdValue : null);
        AuthUserUuid = Primitives.GetTrimmedString(
            primitives.TryGetValue(TasksKeyEnum.AUTH_USER_UUID_INPUT, out var authUserUuidValue) ? authUserUuidValue : null);
    }

    public static GetTaskDto FromPrimitives(IDictionary<string, object?> primitives) => new(primitives);
}
