using TaskCSharp.Core.Domain.Rules;
using TaskCSharp.Modules.Shared.Domain.Enums;
using TaskCSharp.Modules.Shared.GraphQl;
using TaskCSharp.Modules.Shared.Infrastructure.Traits;
using TaskCSharp.Modules.Users.Domain.Entities;
using TaskCSharp.Modules.Users.Domain.Enums;
using TaskCSharp.Modules.Users.Domain.Exceptions;
using TaskCSharp.Modules.Users.Domain.Repositories;
using TaskCSharp.Modules.Users.Domain.Services;

namespace TaskCSharp.Modules.Users.Application.UpdateUser;

/// <summary>
/// UpdateUser service (full replacement: user_name and user_email required).
/// Mirrors Java: modules.users.application.updateuser.UpdateUserService
/// </summary>
public sealed class UpdateUserService
{
    private readonly IUsersReaderSqliteRepository _usersReaderSqliteRepository;
    private readonly IUsersWriterSqliteRepository _usersWriterSqliteRepository;

    public UpdateUserService(
        IUsersReaderSqliteRepository usersReaderSqliteRepository,
        IUsersWriterSqliteRepository usersWriterSqliteRepository)
    {
        _usersReaderSqliteRepository = usersReaderSqliteRepository;
        _usersWriterSqliteRepository = usersWriterSqliteRepository;
    }

    public UpdateUserResultDto Invoke(UpdateUserDto updateUserDto)
    {
        FailIfWrongInput(updateUserDto);
        FailIfWrongFields(updateUserDto);
        var userEntity = TryToGetUserOrFail(updateUserDto);
        FailIfUserNameOrEmailExistsInOtherUser(updateUserDto, userEntity);
        UpdateUser(updateUserDto, userEntity);
        return GetUpdateUserResultDto(userEntity);
    }

    private static void FailIfWrongInput(UpdateUserDto updateUserDto)
    {
        if (updateUserDto.AuthUserId < 1)
            throw new UsersException.Unauthorized();
        if (updateUserDto.UserUuid != updateUserDto.AuthUserUuid)
            throw UsersException.NotFound.ByUuid(updateUserDto.UserUuid);
    }

    private static void FailIfWrongFields(UpdateUserDto updateUserDto)
    {
        var errors = UserFieldsValidator.GetInstance().GetErrors(
            updateUserDto.UserName ?? "",
            updateUserDto.UserEmail ?? "");
        if (errors.Count == 0) return;

        throw new FieldsException(
            GraphQlErrorCodeEnum.CODE_VALIDATION_ERROR,
            ErrorStackTrait.GetInstance().GetErrorStackMessage(
                SharedMessageEnum.FIELDS_VALIDATION_ERRORS,
                errors));
    }

    private UserEntity TryToGetUserOrFail(UpdateUserDto updateUserDto)
    {
        var userEntity = _usersReaderSqliteRepository.FindById(updateUserDto.AuthUserId);
        if (userEntity == null)
            throw UsersException.NotFound.ByUuid(updateUserDto.UserUuid);
        return userEntity;
    }

    private void FailIfUserNameOrEmailExistsInOtherUser(UpdateUserDto updateUserDto, UserEntity currentUserEntity)
    {
        var newUserName = updateUserDto.UserName ?? "";
        if (newUserName != currentUserEntity.UserName)
        {
            var existingUserEntity = _usersReaderSqliteRepository.FindByUserName(newUserName);
            if (existingUserEntity != null && existingUserEntity.Id != currentUserEntity.Id)
                throw UsersException.NameOrEmailExists.ByUserName(newUserName);
        }

        var newUserEmail = updateUserDto.UserEmail ?? "";
        if (newUserEmail != currentUserEntity.UserEmail)
        {
            var existingUserEntity = _usersReaderSqliteRepository.FindByEmail(newUserEmail);
            if (existingUserEntity != null && existingUserEntity.Id != currentUserEntity.Id)
                throw UsersException.NameOrEmailExists.ByEmail(newUserEmail);
        }
    }

    private void UpdateUser(UpdateUserDto updateUserDto, UserEntity userEntity)
    {
        userEntity.Update(
            userName: updateUserDto.UserName ?? "",
            userEmail: updateUserDto.UserEmail ?? "");
        _usersWriterSqliteRepository.Save(userEntity);
    }

    private static UpdateUserResultDto GetUpdateUserResultDto(UserEntity userEntity) =>
        UpdateUserResultDto.FromPrimitives(userEntity.ToPrimitives());
}
