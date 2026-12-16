namespace TaskCSharp.Modules.Shared.GraphQl;

/// <summary>
/// GraphQL transport error messages and codes.
/// </summary>
public static class GraphQlMessageEnum
{
    public const string GRAPHQL_QUERY_IS_REQUIRED = "GraphQL query is required";
    public const string MISSING_OR_INVALID_API_TOKEN = "Missing or invalid API token";
    public const string INTERNAL_SERVER_ERROR = "Internal server error";
    public const string UNEXPECTED_ERROR = "An unexpected error has occurred";
    public const string VALIDATION_ERROR = "Validation failed";
    public const string AUTH_PREFIX = "Bearer ";
}
