using System.Collections.Generic;
using TaskCSharp.Modules.Shared.Infrastructure.Components.Password;
using TaskCSharp.Modules.Shared.Infrastructure.Components.Token;
using TaskCSharp.Modules.Users.Domain.Entities;
using TaskCSharp.Modules.Users.Domain.Enums;
using TaskCSharp.Modules.Users.Domain.Exceptions;
using TaskCSharp.Modules.Users.Domain.Repositories;

namespace TaskCSharp.Modules.Users.Application.LogInUser;

/// <summary>
/// LogInUser service - bcrypt verify, token rotation.
/// Mirrors Java: modules.users.application.loginuser.LogInUserService
/// </summary>
public sealed class LogInUserService
{
    private readonly IUsersReaderSqliteRepository _usersReaderSqliteRepository;
    private readonly IUsersWriterSqliteRepository _usersWriterSqliteRepository;
    private readonly PasswordHasher _passwordHasher;
    private readonly TokenGenerator _tokenGenerator;

    public LogInUserService(
        IUsersReaderSqliteRepository usersReaderSqliteRepository,
        IUsersWriterSqliteRepository usersWriterSqliteRepository)
    {
        _usersReaderSqliteRepository = usersReaderSqliteRepository;
        _usersWriterSqliteRepository = usersWriterSqliteRepository;
        _passwordHasher = PasswordHasher.GetInstance();
        _tokenGenerator = TokenGenerator.GetInstance();
    }

    public LogInUserResultDto Invoke(LogInUserDto logInUserDto)
    {
        FailIfWrongInput(logInUserDto);
        var userEntity = TryToGetUserByCredentialsOrFail(logInUserDto);
        var apiToken = RotateToken(userEntity);
        var updatedUserEntity = _usersReaderSqliteRepository.FindById(userEntity.Id) ?? userEntity;
        return GetLogInUserResultDto(updatedUserEntity, apiToken);
    }

    private static void FailIfWrongInput(LogInUserDto logInUserDto)
    {
        if (string.IsNullOrWhiteSpace(logInUserDto.UserName) ||
            string.IsNullOrWhiteSpace(logInUserDto.Password))
        {
            throw new UsersException.InvalidCredentials();
        }
    }

    private UserEntity TryToGetUserByCredentialsOrFail(LogInUserDto logInUserDto)
    {
        var userEntity = _usersReaderSqliteRepository.FindByUserName(logInUserDto.UserName);
        var passwordHash = userEntity?.PasswordHash ?? "";
        if (userEntity == null || !_passwordHasher.IsPasswordValid(logInUserDto.Password, passwordHash))
            throw new UsersException.InvalidCredentials();
        return userEntity;
    }

    private string RotateToken(UserEntity userEntity)
    {
        var apiToken = _tokenGenerator.GetNewToken();
        userEntity.RotateToken(_tokenGenerator.GetTokenHash(apiToken));
        _usersWriterSqliteRepository.Save(userEntity);
        return apiToken;
    }

    private static LogInUserResultDto GetLogInUserResultDto(UserEntity userEntity, string apiToken)
    {
        var loginPrimitives = userEntity.ToPrimitives();
        loginPrimitives[UsersKeyEnum.API_TOKEN] = apiToken;
        return LogInUserResultDto.FromPrimitives(loginPrimitives);
    }
}
