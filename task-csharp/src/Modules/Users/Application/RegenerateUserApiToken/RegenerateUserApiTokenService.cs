using System.Collections.Generic;
using TaskCSharp.Modules.Shared.Infrastructure.Components.Token;
using TaskCSharp.Modules.Users.Domain.Enums;
using TaskCSharp.Modules.Users.Domain.Exceptions;
using TaskCSharp.Modules.Users.Domain.Repositories;

namespace TaskCSharp.Modules.Users.Application.RegenerateUserApiToken;

/// <summary>
/// RegenerateUserApiToken service: previous token stops working immediately.
/// Mirrors Java: modules.users.application.regenerateuserapitoken.RegenerateUserApiTokenService
/// </summary>
public sealed class RegenerateUserApiTokenService
{
    private readonly IUsersReaderSqliteRepository _usersReaderSqliteRepository;
    private readonly IUsersWriterSqliteRepository _usersWriterSqliteRepository;
    private readonly TokenGenerator _tokenGenerator;

    public RegenerateUserApiTokenService(
        IUsersReaderSqliteRepository usersReaderSqliteRepository,
        IUsersWriterSqliteRepository usersWriterSqliteRepository)
    {
        _usersReaderSqliteRepository = usersReaderSqliteRepository;
        _usersWriterSqliteRepository = usersWriterSqliteRepository;
        _tokenGenerator = TokenGenerator.GetInstance();
    }

    public RegenerateUserApiTokenResultDto Invoke(RegenerateUserApiTokenDto regenerateUserApiTokenDto)
    {
        FailIfWrongInput(regenerateUserApiTokenDto);
        var userEntity = TryToGetUserOrFail(regenerateUserApiTokenDto);
        var apiToken = _tokenGenerator.GetNewToken();
        userEntity.RotateToken(_tokenGenerator.GetTokenHash(apiToken));
        _usersWriterSqliteRepository.Save(userEntity);
        return RegenerateUserApiTokenResultDto.FromPrimitives(new Dictionary<string, object?>
        {
            [UsersKeyEnum.USER_UUID] = regenerateUserApiTokenDto.UserUuid,
            [UsersKeyEnum.API_TOKEN] = apiToken
        });
    }

    private static void FailIfWrongInput(RegenerateUserApiTokenDto regenerateUserApiTokenDto)
    {
        if (regenerateUserApiTokenDto.AuthUserId < 1)
            throw new UsersException.Unauthorized();
        if (regenerateUserApiTokenDto.UserUuid != regenerateUserApiTokenDto.AuthUserUuid)
            throw UsersException.NotFound.ByUuid(regenerateUserApiTokenDto.UserUuid);
    }

    private Domain.Entities.UserEntity TryToGetUserOrFail(RegenerateUserApiTokenDto regenerateUserApiTokenDto)
    {
        var userEntity = _usersReaderSqliteRepository.FindById(regenerateUserApiTokenDto.AuthUserId);
        if (userEntity == null)
            throw UsersException.NotFound.ByUuid(regenerateUserApiTokenDto.UserUuid);
        return userEntity;
    }
}
