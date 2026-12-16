using TaskCSharp.Modules.Tasks.Domain.Entities;
using TaskCSharp.Modules.Tasks.Domain.Exceptions;
using TaskCSharp.Modules.Tasks.Domain.Repositories;

namespace TaskCSharp.Modules.Tasks.Application.GetTask;

/// <summary>
/// GetTask service (single task owned by the authenticated user).
/// Mirrors Java: modules.tasks.application.gettask.GetTaskService
/// </summary>
public sealed class GetTaskService
{
    private readonly ITasksReaderSqliteRepository _tasksReaderSqliteRepository;

    public GetTaskService(ITasksReaderSqliteRepository tasksReaderSqliteRepository) =>
        _tasksReaderSqliteRepository = tasksReaderSqliteRepository;

    public GetTaskResultDto Invoke(GetTaskDto getTaskDto)
    {
        FailIfWrongInput(getTaskDto);
        var taskEntity = TryToGetOwnTaskOrFail(getTaskDto);
        return GetTaskResultDto.FromPrimitives(taskEntity.ToPrimitives());
    }

    private static void FailIfWrongInput(GetTaskDto getTaskDto)
    {
        if (getTaskDto.AuthUserId < 1)
            throw new TasksException.Unauthorized();
    }

    private TaskEntity TryToGetOwnTaskOrFail(GetTaskDto getTaskDto)
    {
        var taskEntity = _tasksReaderSqliteRepository.FindByUuid(getTaskDto.TaskUuid);
        if (taskEntity == null || taskEntity.UserId != getTaskDto.AuthUserId)
            throw TasksException.NotFound.ByUuid(getTaskDto.TaskUuid);
        return taskEntity;
    }
}
