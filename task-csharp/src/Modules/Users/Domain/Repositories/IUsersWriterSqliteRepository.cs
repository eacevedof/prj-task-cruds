using TaskCSharp.Modules.Users.Domain.Entities;

namespace TaskCSharp.Modules.Users.Domain.Repositories;

public interface IUsersWriterSqliteRepository
{
    void Save(UserEntity user);
    int Delete(UserEntity user);
}
