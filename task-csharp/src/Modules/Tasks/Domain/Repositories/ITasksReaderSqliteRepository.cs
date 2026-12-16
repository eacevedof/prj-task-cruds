using System.Collections.Generic;
using TaskCSharp.Modules.Tasks.Domain.Entities;

namespace TaskCSharp.Modules.Tasks.Domain.Repositories;

public interface ITasksReaderSqliteRepository
{
    TaskEntity? FindById(long id);
    TaskEntity? FindByUuid(string uuid);
    TaskEntity? FindByUuidAndUserId(string uuid, long userId);
    IEnumerable<TaskEntity> FindByUserId(long userId, int page, int pageSize, string? status, string? type);
    long CountByUserId(long userId, string? status, string? type);
    IEnumerable<TaskEntity> FindByUserIdFiltered(long userId, string? taskText, string? status, string? type, string? targetDateFrom, string? targetDateTo, int limit, int offset);
    long CountByUserIdFiltered(long userId, string? taskText, string? status, string? type, string? targetDateFrom, string? targetDateTo);
    IEnumerable<TaskEntity> FindAll(int page, int pageSize);
    long CountAll();
}
