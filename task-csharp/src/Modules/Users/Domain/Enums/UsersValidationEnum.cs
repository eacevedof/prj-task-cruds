namespace TaskCSharp.Modules.Users.Domain.Enums;

/// <summary>
/// Validation rules and defaults for users.
/// </summary>
public static class UsersValidationEnum
{
    public const int USER_NAME_MIN_LENGTH = 3;
    public const int USER_NAME_MAX_LENGTH = 50;
    public const int USER_EMAIL_MAX_LENGTH = 150;
    public const int PASSWORD_MIN_LENGTH = 8;
    public const int PASSWORD_MAX_BYTES = 72;
    public const int DEFAULT_BCRYPT_COST = 12;
    public const int TOKEN_BYTES = 32;
    public const int SECONDS_PER_MINUTE = 60;

    public const string USER_NAME_PATTERN = @"^[A-Za-z0-9._-]+$";
    public const string EMAIL_PATTERN = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
}
