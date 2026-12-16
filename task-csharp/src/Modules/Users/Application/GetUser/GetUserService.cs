using TaskCSharp.Modules.Users.Domain.Entities;
using TaskCSharp.Modules.Users.Domain.Exceptions;
using TaskCSharp.Modules.Users.Domain.Repositories;

namespace TaskCSharp.Modules.Users.Application.GetUser;

/// <summary>
/// GetUser service (own user by uuid).
/// Mirrors Java: modules.users.application.getuser.GetUserService
/// </summary>
public sealed class GetUserService
{
    private readonly IUsersReaderSqliteRepository _usersReaderSqliteRepository;

    public GetUserService(IUsersReaderSqliteRepository usersReaderSqliteRepository) =>
        _usersReaderSqliteRepository = usersReaderSqliteRepository;

    public GetUserResultDto Invoke(GetUserDto getUserDto)
    {
        FailIfWrongInput(getUserDto);
        var userEntity = TryToGetUserOrFail(getUserDto);
        return GetUserResultDto.FromPrimitives(userEntity.ToPrimitives());
    }

    private static void FailIfWrongInput(GetUserDto getUserDto)
    {
        if (getUserDto.AuthUserId < 1)
            throw new UsersException.Unauthorized();
        if (getUserDto.UserUuid != getUserDto.AuthUserUuid)
            throw UsersException.NotFound.ByUuid(getUserDto.UserUuid);
    }

    private UserEntity TryToGetUserOrFail(GetUserDto getUserDto)
    {
        var userEntity = _usersReaderSqliteRepository.FindById(getUserDto.AuthUserId);
        if (userEntity == null)
            throw UsersException.NotFound.ByUuid(getUserDto.UserUuid);
        return userEntity;
    }
}
