using System.Collections.Generic;
using TaskCSharp.Modules.Users.Domain.Entities;

namespace TaskCSharp.Modules.Users.Domain.Repositories;

public interface IUsersReaderSqliteRepository
{
    UserEntity? FindById(long id);
    UserEntity? FindByUuid(string uuid);
    UserEntity? FindByUserName(string userName);
    UserEntity? FindByEmail(string email);
    UserEntity? FindByApiTokenHash(string tokenHash);
    IEnumerable<UserEntity> FindAll(int page, int pageSize);
    long CountAll();
}
