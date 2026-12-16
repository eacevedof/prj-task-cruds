using TaskCSharp.Core.Domain.Rules;
using TaskCSharp.Modules.Shared.Domain.Enums;
using TaskCSharp.Modules.Shared.GraphQl;
using TaskCSharp.Modules.Shared.Infrastructure.Components.Password;
using TaskCSharp.Modules.Shared.Infrastructure.Components.Token;
using TaskCSharp.Modules.Shared.Infrastructure.Traits;
using TaskCSharp.Modules.Users.Domain.Entities;
using TaskCSharp.Modules.Users.Domain.Enums;
using TaskCSharp.Modules.Users.Domain.Exceptions;
using TaskCSharp.Modules.Users.Domain.Repositories;
using TaskCSharp.Modules.Users.Domain.Services;

namespace TaskCSharp.Modules.Users.Application.CreateUser;

/// <summary>
/// CreateUser service.
/// Mirrors Java: modules.users.application.createuser.CreateUserService
/// </summary>
public sealed class CreateUserService
{
    private readonly IUsersReaderSqliteRepository _usersReaderSqliteRepository;
    private readonly IUsersWriterSqliteRepository _usersWriterSqliteRepository;
    private readonly PasswordHasher _passwordHasher;
    private readonly TokenGenerator _tokenGenerator;
    private readonly int _bcryptCost;

    public CreateUserService(
        IUsersReaderSqliteRepository usersReaderSqliteRepository,
        IUsersWriterSqliteRepository usersWriterSqliteRepository,
        int bcryptCost = UsersValidationEnum.DEFAULT_BCRYPT_COST)
    {
        _usersReaderSqliteRepository = usersReaderSqliteRepository;
        _usersWriterSqliteRepository = usersWriterSqliteRepository;
        _passwordHasher = PasswordHasher.GetInstance();
        _tokenGenerator = TokenGenerator.GetInstance();
        _bcryptCost = bcryptCost;
    }

    public CreateUserResultDto Invoke(CreateUserDto createUserDto)
    {
        FailIfWrongInput(createUserDto);
        FailIfUserNameOrEmailExists(createUserDto);
        var (userEntity, apiToken) = CreateUser(createUserDto);
        return GetCreateUserResultDto(userEntity, apiToken);
    }

    private static void FailIfWrongInput(CreateUserDto createUserDto)
    {
        var validator = UserFieldsValidator.GetInstance();
        var errors = new List<string>(validator.GetErrors(createUserDto.UserName, createUserDto.UserEmail));
        errors.AddRange(validator.GetPasswordErrors(createUserDto.Password));
        if (errors.Count == 0) return;

        throw new FieldsException(
            GraphQlErrorCodeEnum.CODE_VALIDATION_ERROR,
            ErrorStackTrait.GetInstance().GetErrorStackMessage(
                SharedMessageEnum.FIELDS_VALIDATION_ERRORS,
                errors));
    }

    private void FailIfUserNameOrEmailExists(CreateUserDto createUserDto)
    {
        if (_usersReaderSqliteRepository.FindByUserName(createUserDto.UserName) != null)
            throw UsersException.NameOrEmailExists.ByUserName(createUserDto.UserName);

        if (_usersReaderSqliteRepository.FindByEmail(createUserDto.UserEmail) != null)
            throw UsersException.NameOrEmailExists.ByEmail(createUserDto.UserEmail);
    }

    private (UserEntity UserEntity, string ApiToken) CreateUser(CreateUserDto createUserDto)
    {
        var apiToken = _tokenGenerator.GetNewToken();
        var userEntity = UserEntity.Create(
            createUserDto.UserName,
            createUserDto.UserEmail,
            _passwordHasher.GetPasswordHash(createUserDto.Password, _bcryptCost));
        userEntity.RotateToken(_tokenGenerator.GetTokenHash(apiToken));
        _usersWriterSqliteRepository.Save(userEntity);
        return (userEntity, apiToken);
    }

    private static CreateUserResultDto GetCreateUserResultDto(UserEntity userEntity, string apiToken)
    {
        var createUserPrimitives = userEntity.ToPrimitives();
        createUserPrimitives[UsersKeyEnum.API_TOKEN] = apiToken;
        return CreateUserResultDto.FromPrimitives(createUserPrimitives);
    }
}
