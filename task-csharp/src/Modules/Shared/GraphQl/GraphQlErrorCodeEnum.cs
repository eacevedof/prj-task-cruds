namespace TaskCSharp.Modules.Shared.GraphQl;

/// <summary>
/// HTTP-equivalent codes exposed in GraphQL errors extensions.code.
/// </summary>
public static class GraphQlErrorCodeEnum
{
    public const int BAD_REQUEST = 400;
    public const int UNAUTHORIZED = 401;
    public const int FORBIDDEN = 403;
    public const int NOT_FOUND = 404;
    public const int CONFLICT = 409;
    public const int INTERNAL_SERVER_ERROR = 500;

    public const string CODE_UNAUTHORIZED = "UNAUTHORIZED";
    public const string CODE_INVALID_CREDENTIALS = "INVALID_CREDENTIALS";
    public const string CODE_USER_NO_PASSWORD = "USER_NO_PASSWORD";
    public const string CODE_FORBIDDEN = "FORBIDDEN";
    public const string CODE_USER_NOT_FOUND = "USER_NOT_FOUND";
    public const string CODE_TASK_NOT_FOUND = "TASK_NOT_FOUND";
    public const string CODE_NOT_FOUND = "NOT_FOUND";
    public const string CODE_USER_NAME_OR_EMAIL_EXISTS = "USER_NAME_OR_EMAIL_EXISTS";
    public const string CODE_CONFLICT = "CONFLICT";
    public const string CODE_VALIDATION_ERROR = "VALIDATION_ERROR";
    public const string CODE_INTERNAL_SERVER_ERROR = "INTERNAL_SERVER_ERROR";
}
