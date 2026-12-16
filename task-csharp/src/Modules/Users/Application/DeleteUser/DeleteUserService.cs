using System.Collections.Generic;
using TaskCSharp.Modules.Users.Domain.Entities;
using TaskCSharp.Modules.Users.Domain.Enums;
using TaskCSharp.Modules.Users.Domain.Exceptions;
using TaskCSharp.Modules.Users.Domain.Repositories;

namespace TaskCSharp.Modules.Users.Application.DeleteUser;

/// <summary>
/// DeleteUser service (physical delete; tasks are removed by FK cascade).
/// Mirrors Java: modules.users.application.deleteuser.DeleteUserService
/// </summary>
public sealed class DeleteUserService
{
    private readonly IUsersReaderSqliteRepository _usersReaderSqliteRepository;
    private readonly IUsersWriterSqliteRepository _usersWriterSqliteRepository;

    public DeleteUserService(
        IUsersReaderSqliteRepository usersReaderSqliteRepository,
        IUsersWriterSqliteRepository usersWriterSqliteRepository)
    {
        _usersReaderSqliteRepository = usersReaderSqliteRepository;
        _usersWriterSqliteRepository = usersWriterSqliteRepository;
    }

    public DeleteUserResultDto Invoke(DeleteUserDto deleteUserDto)
    {
        FailIfWrongInput(deleteUserDto);
        var userEntity = TryToGetUserOrFail(deleteUserDto);
        var affected = _usersWriterSqliteRepository.Delete(userEntity);
        return DeleteUserResultDto.FromPrimitives(new Dictionary<string, object?>
        {
            [UsersKeyEnum.USER_UUID] = deleteUserDto.UserUuid,
            [UsersKeyEnum.AFFECTED] = affected
        });
    }

    private static void FailIfWrongInput(DeleteUserDto deleteUserDto)
    {
        if (deleteUserDto.AuthUserId < 1)
            throw new UsersException.Unauthorized();
        if (deleteUserDto.UserUuid != deleteUserDto.AuthUserUuid)
            throw UsersException.NotFound.ByUuid(deleteUserDto.UserUuid);
    }

    private UserEntity TryToGetUserOrFail(DeleteUserDto deleteUserDto)
    {
        var userEntity = _usersReaderSqliteRepository.FindById(deleteUserDto.AuthUserId);
        if (userEntity == null)
            throw UsersException.NotFound.ByUuid(deleteUserDto.UserUuid);
        return userEntity;
    }
}
