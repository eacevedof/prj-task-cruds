using TaskCSharp.Modules.Tasks.Domain.Entities;

namespace TaskCSharp.Modules.Tasks.Domain.Repositories;

public interface ITasksWriterSqliteRepository
{
    void Save(TaskEntity task);
    int Delete(TaskEntity task);
}
