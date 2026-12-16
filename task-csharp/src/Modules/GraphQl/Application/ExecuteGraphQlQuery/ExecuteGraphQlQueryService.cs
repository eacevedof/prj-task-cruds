using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GraphQL;
using GraphQL.Execution;
using GraphQL.Types;
using GraphQL.Validation;
using TaskCSharp.Core.Domain.Rules;
using TaskCSharp.Modules.GraphQl.Infrastructure.GraphQl;
using TaskCSharp.Modules.GraphQl.Infrastructure.Validators;
using TaskCSharp.Modules.GraphQl.Infrastructure.Providers;
using TaskCSharp.Modules.Shared.GraphQl;

namespace TaskCSharp.Modules.GraphQl.Application.ExecuteGraphQlQuery;

/// <summary>
/// Execute GraphQL query service.
/// Mirrors Java/PHP: ExecuteGraphQlQueryService
/// </summary>
public sealed class ExecuteGraphQlQueryService
{
    private const string DEFAULT_FIELD_RESOLVER_TYPE_NAME = "NameFieldResolver";

    private readonly GraphQlSchemaProvidersRegistry _graphQlSchemaProvidersRegistry;
    private readonly IDocumentExecuter _documentExecuter;
    private readonly ISchema _schema;

    public ExecuteGraphQlQueryService(GraphQlSchemaProvidersRegistry graphQlSchemaProvidersRegistry)
    {
        _graphQlSchemaProvidersRegistry = graphQlSchemaProvidersRegistry;
        _documentExecuter = new DocumentExecuter();

        var combinedSchema = _graphQlSchemaProvidersRegistry.GetCombinedSchema();
        _schema = Schema.For(combinedSchema, schemaBuilder =>
        {
            var fieldResolvers = _graphQlSchemaProvidersRegistry.GetAllResolvers();
            foreach (var (fieldName, fieldResolver) in fieldResolvers)
            {
                var resolverFieldParts = fieldName.Split(
                    GraphQlEnum.FIELD_SEPARATOR,
                    GraphQlEnum.RESOLVER_FIELD_PARTS_COUNT);
                if (resolverFieldParts.Length == GraphQlEnum.RESOLVER_FIELD_PARTS_COUNT)
                {
                    schemaBuilder.Types
                        .For(resolverFieldParts[0])
                        .FieldFor(resolverFieldParts[1])
                        .Resolver = fieldResolver;
                }
            }
        });

        _schema.Initialize();
        var dictionaryFieldResolver = new DictionaryFieldResolver();
        foreach (var schemaType in _schema.AllTypes)
        {
            if (schemaType is not IObjectGraphType objectGraphType)
                continue;

            foreach (var fieldType in objectGraphType.Fields)
            {
                if (fieldType.Resolver == null ||
                    fieldType.Resolver.GetType().Name == DEFAULT_FIELD_RESOLVER_TYPE_NAME)
                {
                    fieldType.Resolver = dictionaryFieldResolver;
                }
            }
        }
    }

    public ExecuteGraphQlResultDto Invoke(
        ExecuteGraphQlRequestDto executeGraphQlRequestDto,
        GraphQlRequestContext graphQlRequestContext)
    {
        var executionResult = _documentExecuter.ExecuteAsync(options =>
        {
            options.Schema = _schema;
            options.Root = graphQlRequestContext;
            options.Query = executeGraphQlRequestDto.Query;
            options.OperationName = executeGraphQlRequestDto.OperationName;
            options.Variables = executeGraphQlRequestDto.Variables.ToInputs();
            options.ValidationRules = DocumentValidator.CoreRules
                .Concat([new QueryDepthRule(GraphQlEnum.MAX_QUERY_DEPTH)]);
            options.UnhandledExceptionDelegate = unhandledExceptionContext =>
            {
                var originalException =
                    unhandledExceptionContext.OriginalException ?? unhandledExceptionContext.Exception;
                if (originalException is AppException appException)
                {
                    var errorCode = MapErrorCode(appException);
                    var errorMessages = new List<string>();
                    if (appException is FieldsException fieldsException && fieldsException.GetErrors().Count > 0)
                    {
                        foreach (var fieldErrors in fieldsException.GetErrors())
                            foreach (var fieldErrorMessage in fieldErrors.Value)
                                errorMessages.Add($"{fieldErrors.Key}: {fieldErrorMessage}");
                    }
                    if (errorMessages.Count == 0)
                        errorMessages.Add(appException.Message);

                    unhandledExceptionContext.Exception = new ExecutionError(appException.Message)
                    {
                        Extensions = new Dictionary<string, object?>
                        {
                            [GraphQlEnum.KEY_EXTENSION_CODE] = errorCode,
                            [GraphQlEnum.KEY_ERRORS] = errorMessages
                        }
                    };
                }
                else
                {
                    unhandledExceptionContext.Exception =
                        new ExecutionError(GraphQlEnum.MESSAGE_INTERNAL_SERVER_ERROR)
                        {
                            Extensions = new Dictionary<string, object?>
                            {
                                [GraphQlEnum.KEY_EXTENSION_CODE] = GraphQlErrorCodeEnum.INTERNAL_SERVER_ERROR,
                                [GraphQlEnum.KEY_ERRORS] = new List<string> { GraphQlEnum.MESSAGE_UNEXPECTED_ERROR }
                            }
                        };
                }
                return Task.CompletedTask;
            };
        }).GetAwaiter().GetResult();

        var resultPrimitives = new Dictionary<string, object?>();

        var resultData = executionResult.Data is ExecutionNode executionNode
            ? executionNode.ToValue()
            : executionResult.Data;

        if (resultData is IDictionary<string, object?> dataDictionary)
            resultPrimitives[GraphQlEnum.KEY_DATA] = dataDictionary.ToDictionary(kv => kv.Key, kv => kv.Value);

        if (executionResult.Errors?.Count > 0)
        {
            var errorPrimitives = new List<IDictionary<string, object?>>();
            foreach (var executionError in executionResult.Errors)
            {
                var errorPrimitive = new Dictionary<string, object?>
                {
                    [GraphQlEnum.KEY_MESSAGE] = executionError.Message
                };
                if (executionError.Locations != null && executionError.Locations.Count > 0)
                {
                    errorPrimitive[GraphQlEnum.KEY_LOCATIONS] = executionError.Locations
                        .Select(location => new Dictionary<string, object?>
                        {
                            [GraphQlEnum.KEY_LINE] = location.Line,
                            [GraphQlEnum.KEY_COLUMN] = location.Column
                        }).ToList();
                }
                if (executionError.Path != null && executionError.Path.Any())
                    errorPrimitive[GraphQlEnum.KEY_PATH] = executionError.Path.ToList();
                if (executionError.Extensions != null && executionError.Extensions.Count > 0)
                    errorPrimitive[GraphQlEnum.KEY_EXTENSIONS] = executionError.Extensions;
                errorPrimitives.Add(errorPrimitive);
            }
            resultPrimitives[GraphQlEnum.KEY_ERRORS] = errorPrimitives;
        }

        return ExecuteGraphQlResultDto.FromPrimitives(resultPrimitives);
    }

    private static int MapErrorCode(AppException appException)
    {
        if (!appException.IsClientAware)
            return GraphQlErrorCodeEnum.INTERNAL_SERVER_ERROR;

        return appException.Code switch
        {
            GraphQlErrorCodeEnum.CODE_UNAUTHORIZED => GraphQlErrorCodeEnum.UNAUTHORIZED,
            GraphQlErrorCodeEnum.CODE_INVALID_CREDENTIALS => GraphQlErrorCodeEnum.UNAUTHORIZED,
            GraphQlErrorCodeEnum.CODE_USER_NO_PASSWORD => GraphQlErrorCodeEnum.UNAUTHORIZED,
            GraphQlErrorCodeEnum.CODE_FORBIDDEN => GraphQlErrorCodeEnum.FORBIDDEN,
            GraphQlErrorCodeEnum.CODE_USER_NOT_FOUND => GraphQlErrorCodeEnum.NOT_FOUND,
            GraphQlErrorCodeEnum.CODE_TASK_NOT_FOUND => GraphQlErrorCodeEnum.NOT_FOUND,
            GraphQlErrorCodeEnum.CODE_NOT_FOUND => GraphQlErrorCodeEnum.NOT_FOUND,
            GraphQlErrorCodeEnum.CODE_USER_NAME_OR_EMAIL_EXISTS => GraphQlErrorCodeEnum.CONFLICT,
            GraphQlErrorCodeEnum.CODE_CONFLICT => GraphQlErrorCodeEnum.CONFLICT,
            GraphQlErrorCodeEnum.CODE_VALIDATION_ERROR => GraphQlErrorCodeEnum.BAD_REQUEST,
            _ => GraphQlErrorCodeEnum.BAD_REQUEST
        };
    }
}
