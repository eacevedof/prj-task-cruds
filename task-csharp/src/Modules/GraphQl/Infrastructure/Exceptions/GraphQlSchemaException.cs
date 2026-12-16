using System.Collections.Generic;
using TaskCSharp.Modules.Shared.Domain.Enums;

namespace TaskCSharp.Modules.GraphQl.Infrastructure.Exceptions;

/// <summary>
/// GraphQL schema registration error (programmer error, not request error).
/// Mirrors Java: GraphQlSchemaException
/// </summary>
public sealed class GraphQlSchemaException : Exception
{
    public int Code { get; }

    private GraphQlSchemaException(string message, int code) : base(message) => Code = code;

    public static GraphQlSchemaException FieldsAlreadyHaveResolver(
        string typeName,
        IEnumerable<string> fieldNames,
        string schemaProviderClass) =>
        new(
            $"graphql: {typeName}.{string.Join(", ", fieldNames)} already has a resolver ({schemaProviderClass})",
            ExceptionEnum.CODE_INTERNAL_SERVER_ERROR);

    public static GraphQlSchemaException FieldsWithoutResolver(
        string typeName,
        IEnumerable<string> fieldNames) =>
        new(
            $"graphql: {typeName}.{string.Join(", ", fieldNames)} has no resolver",
            ExceptionEnum.CODE_INTERNAL_SERVER_ERROR);
}
