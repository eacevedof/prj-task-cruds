namespace TaskCSharp.Modules.Users.Domain.Enums;

/// <summary>
/// User error messages (same contract as PHP/Java).
/// </summary>
public static class UsersMessageEnum
{
    public const string FIELD_IS_REQUIRED = "field is required";
    public const string MAX_LENGTH_IS_X = "max length is {0}";
    public const string MIN_LENGTH_IS_X = "min length is {0}";
    public const string ONLY_LETTERS_DIGITS_DOT_UNDERSCORE_HYPHEN = "only letters, digits, dot, underscore and hyphen";
    public const string INVALID_EMAIL = "invalid email";
    public const string USER_X_NOT_FOUND = "User {0} not found";
    public const string EMAIL_X_ALREADY_EXISTS = "Email {0} already exists";
    public const string USER_NAME_X_ALREADY_EXISTS = "User name {0} already exists";
    public const string INVALID_USER_NAME_OR_PASSWORD = "Invalid user name or password";
    public const string MISSING_OR_INVALID_API_TOKEN = "Missing or invalid API token";

    // Compatibility constants used by legacy code paths
    public const string USER_NAME_REQUIRED = FIELD_IS_REQUIRED;
    public const string USER_NAME_LENGTH = MIN_LENGTH_IS_X;
    public const string USER_NAME_PATTERN = ONLY_LETTERS_DIGITS_DOT_UNDERSCORE_HYPHEN;
    public const string USER_EMAIL_REQUIRED = FIELD_IS_REQUIRED;
    public const string USER_EMAIL_MAX_LENGTH = MAX_LENGTH_IS_X;
    public const string USER_EMAIL_INVALID = INVALID_EMAIL;
    public const string PASSWORD_REQUIRED = FIELD_IS_REQUIRED;
    public const string PASSWORD_MIN_LENGTH = MIN_LENGTH_IS_X;
    public const string PASSWORD_MAX_LENGTH = MAX_LENGTH_IS_X;
    public const string INVALID_CREDENTIALS = INVALID_USER_NAME_OR_PASSWORD;
    public const string USER_NOT_FOUND_FORMAT = USER_X_NOT_FOUND;
    public const string USER_ALREADY_EXISTS_FORMAT = USER_NAME_X_ALREADY_EXISTS;
    public const string FIELD_ALREADY_TAKEN_FORMAT = "{0} already exists";
    public const string VALIDATION_FAILED = "Validation failed";
    public const string AT_LEAST_ONE_FIELD = FIELD_IS_REQUIRED;
    public const string ACCESS_DENIED = "Access denied";
}
