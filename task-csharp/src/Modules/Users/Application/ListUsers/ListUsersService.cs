using TaskCSharp.Modules.Users.Domain.Enums;
using TaskCSharp.Modules.Users.Domain.Entities;
using TaskCSharp.Modules.Users.Domain.Exceptions;
using TaskCSharp.Modules.Users.Domain.Repositories;

namespace TaskCSharp.Modules.Users.Application.ListUsers;

/// <summary>
/// ListUsers service.
/// Mirrors PHP: ListUsersService
/// </summary>
public sealed class ListUsersService
{
    private readonly IUsersReaderSqliteRepository _usersReaderSqliteRepository;

    public ListUsersService(IUsersReaderSqliteRepository usersReaderSqliteRepository) =>
        _usersReaderSqliteRepository = usersReaderSqliteRepository;

    public IEnumerable<ListUsersResultDto> Invoke(ListUsersDto listUsersDto)
    {
        if (listUsersDto.AuthUserId < 1)
            throw new UsersException.Unauthorized();
        var userEntity = _usersReaderSqliteRepository.FindById(listUsersDto.AuthUserId);
        return userEntity == null
            ? Array.Empty<ListUsersResultDto>()
            : new[] { ListUsersResultDto.FromPrimitives(userEntity.ToPrimitives()) };
    }
}