using System.Collections.Generic;
using TaskCSharp.Modules.Shared.Infrastructure.Components.Token;
using TaskCSharp.Modules.Users.Domain.Entities;
using TaskCSharp.Modules.Users.Domain.Exceptions;
using TaskCSharp.Modules.Users.Domain.Repositories;

namespace TaskCSharp.Modules.Users.Application.AuthenticateUser;

/// <summary>
/// Bearer token -> user. Same error for missing and unknown token.
/// Mirrors Java: modules.users.application.authenticateuser.AuthenticateUserService
/// </summary>
public sealed class AuthenticateUserService
{
    private readonly IUsersReaderSqliteRepository _usersReaderSqliteRepository;
    private readonly TokenGenerator _tokenGenerator;

    public AuthenticateUserService(IUsersReaderSqliteRepository usersReaderSqliteRepository)
    {
        _usersReaderSqliteRepository = usersReaderSqliteRepository;
        _tokenGenerator = TokenGenerator.GetInstance();
    }

    public AuthenticateUserResultDto Invoke(AuthenticateUserDto authenticateUserDto)
    {
        if (string.IsNullOrEmpty(authenticateUserDto.ApiToken))
            throw new UsersException.Unauthorized();

        var userEntity = TryToGetUserByApiTokenOrFail(authenticateUserDto);
        return AuthenticateUserResultDto.FromPrimitives(new Dictionary<string, object?>
        {
            ["userId"] = userEntity.Id,
            ["userUuid"] = userEntity.UserUuid
        });
    }

    private UserEntity TryToGetUserByApiTokenOrFail(AuthenticateUserDto authenticateUserDto)
    {
        var userEntity = _usersReaderSqliteRepository.FindByApiTokenHash(
            _tokenGenerator.GetTokenHash(authenticateUserDto.ApiToken));
        if (userEntity == null)
            throw new UsersException.Unauthorized();
        return userEntity;
    }
}
