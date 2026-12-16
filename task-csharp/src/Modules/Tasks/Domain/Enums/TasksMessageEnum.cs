namespace TaskCSharp.Modules.Tasks.Domain.Enums;

/// <summary>
/// Task error messages (same contract as PHP/Java).
/// </summary>
public static class TasksMessageEnum
{
    public const string FIELD_IS_REQUIRED = "field is required";
    public const string MAX_LENGTH_IS_X = "max length is {0}";
    public const string ALLOWED_VALUES_ARE_X = "allowed values are {0}";
    public const string INVALID_DATE_FORMAT_X = "invalid date, expected format {0}";
    public const string TASK_X_NOT_FOUND = "Task {0} not found";
    public const string USER_X_NOT_FOUND = "User {0} not found";
    public const string MISSING_OR_INVALID_API_TOKEN = "Missing or invalid API token";
    public const string MIN_VALUE_IS_X = "min value is {0}";
    public const string VALUE_BETWEEN_X_AND_X = "value must be between {0} and {1}";
    public const string DATE_TO_BEFORE_DATE_FROM = "must be on or after target_date_from";

    // Compatibility constants used by legacy code paths
    public const string TASK_TITLE_REQUIRED = FIELD_IS_REQUIRED;
    public const string TASK_TITLE_MAX_LENGTH = MAX_LENGTH_IS_X;
    public const string TASK_STATUS_INVALID = ALLOWED_VALUES_ARE_X;
    public const string TASK_TYPE_INVALID = ALLOWED_VALUES_ARE_X;
    public const string TARGET_DATE_INVALID = INVALID_DATE_FORMAT_X;
    public const string TASK_DESCRIPTION_MAX_LENGTH = MAX_LENGTH_IS_X;
    public const string TASK_NOT_FOUND = TASK_X_NOT_FOUND;
    public const string VALIDATION_FAILED = "Validation failed";
    public const string AT_LEAST_ONE_FIELD = FIELD_IS_REQUIRED;
    public const string TITLE_CANNOT_BE_EMPTY = FIELD_IS_REQUIRED;
    public const string PAGE_MIN = MIN_VALUE_IS_X;
    public const string PAGE_SIZE_RANGE = VALUE_BETWEEN_X_AND_X;
    public const string TARGET_DATE_TO_BEFORE_FROM = DATE_TO_BEFORE_DATE_FROM;
    public const string INVALID_VALUE = ALLOWED_VALUES_ARE_X;
}
