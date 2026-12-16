using System.Collections.Generic;
using TaskCSharp.Modules.Tasks.Domain.Entities;
using TaskCSharp.Modules.Tasks.Domain.Enums;
using TaskCSharp.Modules.Tasks.Domain.Exceptions;
using TaskCSharp.Modules.Tasks.Domain.Repositories;

namespace TaskCSharp.Modules.Tasks.Application.DeleteTask;

/// <summary>
/// DeleteTask service.
/// Mirrors Java: modules.tasks.application.deletetask.DeleteTaskService
/// </summary>
public sealed class DeleteTaskService
{
    private readonly ITasksReaderSqliteRepository _tasksReaderSqliteRepository;
    private readonly ITasksWriterSqliteRepository _tasksWriterSqliteRepository;

    public DeleteTaskService(
        ITasksReaderSqliteRepository tasksReaderSqliteRepository,
        ITasksWriterSqliteRepository tasksWriterSqliteRepository)
    {
        _tasksReaderSqliteRepository = tasksReaderSqliteRepository;
        _tasksWriterSqliteRepository = tasksWriterSqliteRepository;
    }

    public DeleteTaskResultDto Invoke(DeleteTaskDto deleteTaskDto)
    {
        FailIfWrongInput(deleteTaskDto);
        var taskEntity = TryToGetOwnTaskOrFail(deleteTaskDto);
        var affected = _tasksWriterSqliteRepository.Delete(taskEntity);
        return DeleteTaskResultDto.FromPrimitives(new Dictionary<string, object?>
        {
            [TasksKeyEnum.TASK_UUID] = taskEntity.TaskUuid,
            [TasksKeyEnum.AFFECTED] = affected
        });
    }

    private static void FailIfWrongInput(DeleteTaskDto deleteTaskDto)
    {
        if (deleteTaskDto.AuthUserId < 1)
            throw new TasksException.Unauthorized();
    }

    private TaskEntity TryToGetOwnTaskOrFail(DeleteTaskDto deleteTaskDto)
    {
        var taskEntity = _tasksReaderSqliteRepository.FindByUuidAndUserId(
            deleteTaskDto.TaskUuid,
            deleteTaskDto.AuthUserId);
        if (taskEntity == null)
            throw TasksException.NotFound.ByUuid(deleteTaskDto.TaskUuid);
        return taskEntity;
    }
}
