using GraphQL.Resolvers;
using System.Collections.Generic;
using GraphQL;
using GraphQL.Types;

namespace TaskCSharp.Modules.Shared.GraphQl;

/// <summary>
/// Interface for GraphQL schema providers (per module).
/// Mirrors PHP: InterfaceGraphQlSchemaProvider
/// </summary>
public interface IGraphQlSchemaProvider
{
    string GetGraphQlFileContent();
    IReadOnlyDictionary<string, IFieldResolver> GetControllerResolvers();
    string GetTypeName(); // e.g., "User", "Task"
}