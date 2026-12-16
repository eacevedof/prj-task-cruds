using TaskCSharp.Core.Domain.Rules;
using TaskCSharp.Modules.Shared.Domain.Enums;
using TaskCSharp.Modules.Shared.GraphQl;
using TaskCSharp.Modules.Shared.Infrastructure.Traits;
using TaskCSharp.Modules.Tasks.Domain.Entities;
using TaskCSharp.Modules.Tasks.Domain.Enums;
using TaskCSharp.Modules.Tasks.Domain.Exceptions;
using TaskCSharp.Modules.Tasks.Domain.Repositories;
using TaskCSharp.Modules.Tasks.Domain.Services;

namespace TaskCSharp.Modules.Tasks.Application.UpdateTask;

/// <summary>
/// UpdateTask service (full replacement; same rules and defaults as create).
/// Mirrors Java: modules.tasks.application.updatetask.UpdateTaskService
/// </summary>
public sealed class UpdateTaskService
{
    private readonly ITasksReaderSqliteRepository _tasksReaderSqliteRepository;
    private readonly ITasksWriterSqliteRepository _tasksWriterSqliteRepository;

    public UpdateTaskService(
        ITasksReaderSqliteRepository tasksReaderSqliteRepository,
        ITasksWriterSqliteRepository tasksWriterSqliteRepository)
    {
        _tasksReaderSqliteRepository = tasksReaderSqliteRepository;
        _tasksWriterSqliteRepository = tasksWriterSqliteRepository;
    }

    public UpdateTaskResultDto Invoke(UpdateTaskDto updateTaskDto)
    {
        FailIfWrongInput(updateTaskDto);
        var taskEntity = TryToGetOwnTaskOrFail(updateTaskDto);
        var taskStatus = string.IsNullOrEmpty(updateTaskDto.TaskStatus)
            ? TaskStatusEnum.DEFAULT
            : updateTaskDto.TaskStatus;
        var taskType = string.IsNullOrEmpty(updateTaskDto.TaskType)
            ? TaskTypeEnum.DEFAULT
            : updateTaskDto.TaskType;
        taskEntity.Replace(
            title: updateTaskDto.TaskTitle ?? "",
            status: taskStatus,
            type: taskType,
            targetDate: updateTaskDto.TargetDate,
            description: updateTaskDto.TaskDescription);
        FailIfWrongFields(taskEntity);
        _tasksWriterSqliteRepository.Save(taskEntity);
        return UpdateTaskResultDto.FromPrimitives(taskEntity.ToPrimitives());
    }

    private static void FailIfWrongInput(UpdateTaskDto updateTaskDto)
    {
        if (updateTaskDto.AuthUserId < 1)
            throw new TasksException.Unauthorized();
    }

    private TaskEntity TryToGetOwnTaskOrFail(UpdateTaskDto updateTaskDto)
    {
        var taskEntity = _tasksReaderSqliteRepository.FindByUuidAndUserId(
            updateTaskDto.TaskUuid,
            updateTaskDto.AuthUserId);
        if (taskEntity == null)
            throw TasksException.NotFound.ByUuid(updateTaskDto.TaskUuid);
        return taskEntity;
    }

    private static void FailIfWrongFields(TaskEntity taskEntity)
    {
        var errors = TaskFieldsValidator.GetInstance().GetErrors(taskEntity);
        if (errors.Count == 0) return;
        throw new FieldsException(
            GraphQlErrorCodeEnum.CODE_VALIDATION_ERROR,
            ErrorStackTrait.GetInstance().GetErrorStackMessage(
                SharedMessageEnum.FIELDS_VALIDATION_ERRORS,
                errors));
    }
}
