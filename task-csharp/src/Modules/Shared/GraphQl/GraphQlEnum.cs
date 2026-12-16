namespace TaskCSharp.Modules.Shared.GraphQl;

/// <summary>
/// GraphQL constants.
/// Mirrors PHP: GraphQlEnum.
/// </summary>
public static class GraphQlEnum
{
    public const string TYPE_QUERY = "Query";
    public const string TYPE_MUTATION = "Mutation";
    public const string FIELD_SEPARATOR = ".";
    public const int RESOLVER_FIELD_PARTS_COUNT = 2;
    public const int MAX_QUERY_DEPTH = 5;

    public const string AUTH_HEADER_NAME = "Authorization";
    public const string BEARER_TOKEN_PREFIX = "Bearer ";

    public const string KEY_QUERY = "query";
    public const string KEY_OPERATION_NAME = "operationName";
    public const string KEY_VARIABLES = "variables";
    public const string KEY_EXTENSIONS = "extensions";
    public const string KEY_DATA = "data";
    public const string KEY_ERRORS = "errors";
    public const string KEY_MESSAGE = "message";
    public const string KEY_LOCATIONS = "locations";
    public const string KEY_LINE = "line";
    public const string KEY_COLUMN = "column";
    public const string KEY_PATH = "path";
    public const string KEY_CODE = "code";
    public const string KEY_EXTENSION_CODE = "code";
    public const string EXTRA_KEY_FIELD = "field";

    public const string ERROR_CODE_QUERY_DEPTH_EXCEEDED = "QUERY_DEPTH_EXCEEDED";
    public const string MESSAGE_INTERNAL_SERVER_ERROR = "Internal server error";
    public const string MESSAGE_UNEXPECTED_ERROR = "An unexpected error has occurred";
    public const string MESSAGE_EMPTY_REQUEST_BODY = "Empty request body";
    public const string MESSAGE_INVALID_JSON = "Invalid JSON";
}
