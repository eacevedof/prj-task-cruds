using System.Globalization;
using TaskCSharp.Core.Domain.Rules;
using TaskCSharp.Modules.Shared.Domain.Enums;
using TaskCSharp.Modules.Shared.GraphQl;
using TaskCSharp.Modules.Shared.Infrastructure.Traits;
using TaskCSharp.Modules.Tasks.Domain.Entities;
using TaskCSharp.Modules.Tasks.Domain.Enums;
using TaskCSharp.Modules.Tasks.Domain.Exceptions;
using TaskCSharp.Modules.Tasks.Domain.Repositories;
using TaskCSharp.Modules.Tasks.Domain.Services;
using TaskCSharp.Modules.Users.Domain.Entities;
using TaskCSharp.Modules.Users.Domain.Exceptions;
using TaskCSharp.Modules.Users.Domain.Repositories;

namespace TaskCSharp.Modules.Tasks.Application.CreateTask;

/// <summary>
/// CreateTask service - owner is always the authenticated user.
/// Mirrors Java: modules.tasks.application.createtask.CreateTaskService
/// </summary>
public sealed class CreateTaskService
{
    private readonly ITasksWriterSqliteRepository _tasksWriterSqliteRepository;
    private readonly IUsersReaderSqliteRepository _usersReaderSqliteRepository;

    public CreateTaskService(
        ITasksWriterSqliteRepository tasksWriterSqliteRepository,
        IUsersReaderSqliteRepository usersReaderSqliteRepository)
    {
        _tasksWriterSqliteRepository = tasksWriterSqliteRepository;
        _usersReaderSqliteRepository = usersReaderSqliteRepository;
    }

    public CreateTaskResultDto Invoke(CreateTaskDto createTaskDto)
    {
        FailIfWrongInput(createTaskDto);
        var userEntity = TryToGetUserOrFail(createTaskDto);
        var taskStatus = string.IsNullOrEmpty(createTaskDto.TaskStatus)
            ? TaskStatusEnum.DEFAULT
            : createTaskDto.TaskStatus;
        var taskType = string.IsNullOrEmpty(createTaskDto.TaskType)
            ? TaskTypeEnum.DEFAULT
            : createTaskDto.TaskType;
        var taskEntity = TaskEntity.Create(
            userId: userEntity.Id,
            title: createTaskDto.TaskTitle,
            status: taskStatus,
            type: taskType,
            targetDate: createTaskDto.TargetDate,
            description: createTaskDto.TaskDescription);
        taskEntity.UserUuid = userEntity.UserUuid;
        FailIfWrongFields(taskEntity);
        _tasksWriterSqliteRepository.Save(taskEntity);
        return CreateTaskResultDto.FromPrimitives(taskEntity.ToPrimitives());
    }

    private static void FailIfWrongInput(CreateTaskDto createTaskDto)
    {
        if (createTaskDto.AuthUserId < 1)
            throw new TasksException.Unauthorized();
    }

    private UserEntity TryToGetUserOrFail(CreateTaskDto createTaskDto)
    {
        var userEntity = _usersReaderSqliteRepository.FindById(createTaskDto.AuthUserId);
        if (userEntity == null)
            throw UsersException.NotFound.ById(createTaskDto.AuthUserId);
        return userEntity;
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
