using System.Collections.Generic;
using TaskCSharp.Core.Domain.Rules;

namespace TaskCSharp.Modules.Shared.GraphQl;

/// <summary>
/// GraphQL-aware exception with extensions (code + field errors).
/// Mirrors PHP: GraphQlException (implements ClientAware + ProvidesExtensions)
/// </summary>
public sealed class GraphQlException : AppException
{
    public IReadOnlyDictionary<string, object?> Extensions { get; }

    public GraphQlException(string code, string message, object? extensions, bool clientAware = true)
        : base(code, message, clientAware)
    {
        Extensions = extensions switch
        {
            IReadOnlyDictionary<string, object?> readOnlyDictionary => readOnlyDictionary,
            IDictionary<string, object?> dictionary => new Dictionary<string, object?>(dictionary),
            null => new Dictionary<string, object?>(),
            _ => new Dictionary<string, object?> { [GraphQlEnum.KEY_ERRORS] = extensions }
        };
    }

    public static GraphQlException ClientAwareExceptionForGraphQL(Exception exception)
    {
        return exception switch
        {
            AppException appException when appException.IsClientAware =>
                new GraphQlException(
                    code: appException.Code,
                    message: appException.Message,
                    extensions: new Dictionary<string, object?>
                    {
                        [GraphQlEnum.KEY_EXTENSION_CODE] = appException.Code,
                        [GraphQlEnum.KEY_ERRORS] = appException is FieldsException fieldsException
                            ? fieldsException.GetErrorStack()
                            : null
                    },
                    clientAware: true),

            _ => InternalServerError(exception.Message)
        };
    }

    public static GraphQlException InternalServerError(string? message = null) =>
        new(
            code: GraphQlErrorCodeEnum.CODE_INTERNAL_SERVER_ERROR,
            message: message ?? GraphQlMessageEnum.INTERNAL_SERVER_ERROR,
            extensions: new Dictionary<string, object?>
            {
                [GraphQlEnum.KEY_EXTENSION_CODE] = GraphQlErrorCodeEnum.INTERNAL_SERVER_ERROR
            },
            clientAware: false);

    public static GraphQlException ValidationError(string field, string message) =>
        new(
            code: GraphQlErrorCodeEnum.CODE_VALIDATION_ERROR,
            message: message,
            extensions: new Dictionary<string, object?>
            {
                [GraphQlEnum.KEY_EXTENSION_CODE] = GraphQlErrorCodeEnum.BAD_REQUEST,
                [GraphQlEnum.EXTRA_KEY_FIELD] = field
            },
            clientAware: true);

    public GraphQlException WithExtensions(object? extensions)
    {
        var newExtensions = new Dictionary<string, object?>(Extensions);
        if (extensions is IDictionary<string, object?> dictionary)
        {
            foreach (var keyValuePair in dictionary)
                newExtensions[keyValuePair.Key] = keyValuePair.Value;
        }
        else if (extensions != null)
        {
            newExtensions[GraphQlEnum.KEY_ERRORS] = extensions;
        }
        return new GraphQlException(Code, Message, newExtensions, IsClientAware);
    }
}
