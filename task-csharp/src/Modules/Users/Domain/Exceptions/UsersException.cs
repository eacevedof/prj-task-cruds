using System.Globalization;
using TaskCSharp.Core.Domain.Rules;
using TaskCSharp.Modules.Shared.GraphQl;
using TaskCSharp.Modules.Users.Domain.Enums;

namespace TaskCSharp.Modules.Users.Domain.Exceptions;

/// <summary>
/// Users domain exceptions with codes.
/// Mirrors Java/PHP: UsersException
/// </summary>
public static class UsersException
{
    public sealed class NotFound : AppException
    {
        public NotFound(string uuid)
            : base(
                GraphQlErrorCodeEnum.CODE_USER_NOT_FOUND,
                string.Format(CultureInfo.InvariantCulture, UsersMessageEnum.USER_X_NOT_FOUND, uuid))
        {
        }

        public static NotFound ByUuid(string uuid) => new(uuid);
        public static NotFound ById(long id) => new($"id {id}");
    }

    public sealed class NameOrEmailExists : AppException
    {
        public NameOrEmailExists(string field, string value)
            : base(
                GraphQlErrorCodeEnum.CODE_USER_NAME_OR_EMAIL_EXISTS,
                field == UsersKeyEnum.USER_NAME
                    ? string.Format(CultureInfo.InvariantCulture, UsersMessageEnum.USER_NAME_X_ALREADY_EXISTS, value)
                    : string.Format(CultureInfo.InvariantCulture, UsersMessageEnum.EMAIL_X_ALREADY_EXISTS, value))
        {
        }

        public static NameOrEmailExists ByUserName(string userName) =>
            new(UsersKeyEnum.USER_NAME, userName);

        public static NameOrEmailExists ByEmail(string userEmail) =>
            new(UsersKeyEnum.USER_EMAIL, userEmail);
    }

    public sealed class InvalidCredentials : AppException
    {
        public InvalidCredentials()
            : base(GraphQlErrorCodeEnum.CODE_INVALID_CREDENTIALS, UsersMessageEnum.INVALID_USER_NAME_OR_PASSWORD)
        {
        }
    }

    public sealed class NoPassword : AppException
    {
        public NoPassword()
            : base(GraphQlErrorCodeEnum.CODE_INVALID_CREDENTIALS, UsersMessageEnum.INVALID_USER_NAME_OR_PASSWORD)
        {
        }
    }

    public sealed class Unauthorized : AppException
    {
        public Unauthorized()
            : base(GraphQlErrorCodeEnum.CODE_UNAUTHORIZED, UsersMessageEnum.MISSING_OR_INVALID_API_TOKEN)
        {
        }
    }

    public sealed class Forbidden : AppException
    {
        public Forbidden(string message = UsersMessageEnum.ACCESS_DENIED)
            : base(GraphQlErrorCodeEnum.CODE_FORBIDDEN, message)
        {
        }
    }

    public sealed class Validation : FieldsException
    {
        public Validation()
            : base(GraphQlErrorCodeEnum.CODE_VALIDATION_ERROR, UsersMessageEnum.VALIDATION_FAILED)
        {
        }
    }
}
