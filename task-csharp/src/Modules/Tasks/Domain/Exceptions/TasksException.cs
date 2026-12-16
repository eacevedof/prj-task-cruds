using System.Globalization;
using TaskCSharp.Core.Domain.Rules;
using TaskCSharp.Modules.Shared.GraphQl;
using TaskCSharp.Modules.Tasks.Domain.Enums;

namespace TaskCSharp.Modules.Tasks.Domain.Exceptions;

/// <summary>
/// Tasks domain exceptions.
/// Mirrors Java/PHP: TasksException
/// </summary>
public static class TasksException
{
    public sealed class NotFound : AppException
    {
        public NotFound(string uuid)
            : base(
                GraphQlErrorCodeEnum.CODE_TASK_NOT_FOUND,
                string.Format(CultureInfo.InvariantCulture, TasksMessageEnum.TASK_X_NOT_FOUND, uuid))
        {
        }

        public static NotFound ByUuid(string uuid) => new(uuid);
    }

    public sealed class UserNotFound : AppException
    {
        public UserNotFound(string uuid)
            : base(
                GraphQlErrorCodeEnum.CODE_USER_NOT_FOUND,
                string.Format(CultureInfo.InvariantCulture, TasksMessageEnum.USER_X_NOT_FOUND, uuid))
        {
        }
    }

    public sealed class NotOwned : AppException
    {
        public NotOwned(string uuid)
            : base(GraphQlErrorCodeEnum.CODE_NOT_FOUND, $"Task {uuid} not found")
        {
        }
    }

    public sealed class Validation : FieldsException
    {
        public Validation()
            : base(GraphQlErrorCodeEnum.CODE_VALIDATION_ERROR, TasksMessageEnum.VALIDATION_FAILED)
        {
        }
    }

    public sealed class Unauthorized : AppException
    {
        public Unauthorized()
            : base(GraphQlErrorCodeEnum.CODE_UNAUTHORIZED, TasksMessageEnum.MISSING_OR_INVALID_API_TOKEN)
        {
        }
    }
}
