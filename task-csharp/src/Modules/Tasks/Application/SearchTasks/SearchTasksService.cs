using System.Collections.Generic;
using TaskCSharp.Core.Domain.Rules;
using TaskCSharp.Modules.Shared.Domain.Enums;
using TaskCSharp.Modules.Shared.GraphQl;
using TaskCSharp.Modules.Shared.Infrastructure.Traits;
using TaskCSharp.Modules.Tasks.Domain.Enums;
using TaskCSharp.Modules.Tasks.Domain.Exceptions;
using TaskCSharp.Modules.Tasks.Domain.Repositories;
using TaskCSharp.Modules.Tasks.Domain.Services;

namespace TaskCSharp.Modules.Tasks.Application.SearchTasks;

/// <summary>
/// Paginated, filtered listing of the authenticated user's tasks (id desc).
/// Mirrors Java: modules.tasks.application.searchtasks.SearchTasksService
/// </summary>
public sealed class SearchTasksService
{
    private readonly ITasksReaderSqliteRepository _tasksReaderSqliteRepository;
    private readonly TasksSearchValidator _tasksSearchValidator = TasksSearchValidator.GetInstance();

    public SearchTasksService(ITasksReaderSqliteRepository tasksReaderSqliteRepository) =>
        _tasksReaderSqliteRepository = tasksReaderSqliteRepository;

    public SearchTasksResultDto Invoke(SearchTasksDto searchTasksDto)
    {
        FailIfWrongInput(searchTasksDto);
        FailIfWrongSearch(searchTasksDto);

        var totalItems = _tasksReaderSqliteRepository.CountByUserIdFiltered(
            searchTasksDto.AuthUserId,
            searchTasksDto.TaskText,
            searchTasksDto.TaskStatus,
            searchTasksDto.TaskType,
            searchTasksDto.TargetDateFrom,
            searchTasksDto.TargetDateTo);
        var taskEntities = _tasksReaderSqliteRepository.FindByUserIdFiltered(
            searchTasksDto.AuthUserId,
            searchTasksDto.TaskText,
            searchTasksDto.TaskStatus,
            searchTasksDto.TaskType,
            searchTasksDto.TargetDateFrom,
            searchTasksDto.TargetDateTo,
            searchTasksDto.PageSize,
            (searchTasksDto.Page - TasksSearchValidator.PAGE_MIN) * searchTasksDto.PageSize);

        var resultPrimitives = new Dictionary<string, object?>
        {
            [TasksKeyEnum.ITEMS] = taskEntities.Select(taskEntity => taskEntity.ToPrimitives()).ToList(),
            [TasksKeyEnum.PAGE] = searchTasksDto.Page,
            [TasksKeyEnum.PAGE_SIZE] = searchTasksDto.PageSize,
            [TasksKeyEnum.TOTAL_ITEMS] = totalItems,
            [TasksKeyEnum.TOTAL_PAGES] = searchTasksDto.PageSize > 0
                ? (int)Math.Ceiling(totalItems / (double)searchTasksDto.PageSize)
                : 0
        };
        return SearchTasksResultDto.FromPrimitives(resultPrimitives);
    }

    private static void FailIfWrongInput(SearchTasksDto searchTasksDto)
    {
        if (searchTasksDto.AuthUserId < 1)
            throw new TasksException.Unauthorized();
        var userUuid = string.IsNullOrEmpty(searchTasksDto.UserUuid)
            ? searchTasksDto.AuthUserUuid
            : searchTasksDto.UserUuid;
        if (userUuid != searchTasksDto.AuthUserUuid)
            throw new TasksException.UserNotFound(userUuid);
    }

    private void FailIfWrongSearch(SearchTasksDto searchTasksDto)
    {
        var errors = _tasksSearchValidator.GetErrors(
            searchTasksDto.TaskStatus,
            searchTasksDto.TaskType,
            searchTasksDto.TargetDateFrom,
            searchTasksDto.TargetDateTo,
            searchTasksDto.Page,
            searchTasksDto.PageSize);
        if (errors.Count == 0) return;

        throw new FieldsException(
            GraphQlErrorCodeEnum.CODE_VALIDATION_ERROR,
            ErrorStackTrait.GetInstance().GetErrorStackMessage(
                SharedMessageEnum.FIELDS_VALIDATION_ERRORS,
                errors));
    }
}
