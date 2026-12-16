using System.Collections.Generic;
using TaskCSharp.Modules.Users.Application.AuthenticateUser;
using TaskCSharp.Modules.Users.Domain.Entities;
using TaskCSharp.Modules.Users.Domain.Exceptions;
using TaskCSharp.Modules.Users.Domain.Repositories;

namespace TaskCSharp.Modules.Users.Application.AuthenticateConsoleUser;

/// <summary>
/// Console identity resolution by user_uuid (no token).
/// Mirrors Java: modules.users.application.authenticateconsoleuser.AuthenticateConsoleUserService
/// </summary>
public sealed class AuthenticateConsoleUserService
{
    private readonly IUsersReaderSqliteRepository _usersReaderSqliteRepository;

    public AuthenticateConsoleUserService(IUsersReaderSqliteRepository usersReaderSqliteRepository) =>
        _usersReaderSqliteRepository = usersReaderSqliteRepository;

    public AuthenticateUserResultDto Invoke(AuthenticateConsoleUserDto authenticateConsoleUserDto)
    {
        if (string.IsNullOrWhiteSpace(authenticateConsoleUserDto.UserUuid))
            throw new UsersException.NotFound("");

        var userEntity = TryToGetUserOrFail(authenticateConsoleUserDto);
        return AuthenticateUserResultDto.FromPrimitives(new Dictionary<string, object?>
        {
            ["userId"] = userEntity.Id,
            ["userUuid"] = userEntity.UserUuid
        });
    }

    private UserEntity TryToGetUserOrFail(AuthenticateConsoleUserDto authenticateConsoleUserDto)
    {
        var userEntity = _usersReaderSqliteRepository.FindByUuid(authenticateConsoleUserDto.UserUuid);
        if (userEntity == null)
            throw new UsersException.NotFound(authenticateConsoleUserDto.UserUuid);
        return userEntity;
    }
}
