using GraphQL.Resolvers;
using System.Collections.Generic;
using GraphQL;
using GraphQL.Types;
using TaskCSharp.Modules.Shared.GraphQl;
using TaskCSharp.Modules.Tasks.Infrastructure.Providers;
using TaskCSharp.Modules.Users.Infrastructure.Providers;

namespace TaskCSharp.Modules.GraphQl.Infrastructure.Providers;

/// <summary>
/// Registry of all GraphQL schema providers.
/// Mirrors PHP: GraphQlSchemaProvidersRegistry::getAllModulesProviders()
/// </summary>
public sealed class GraphQlSchemaProvidersRegistry
{
    private readonly IReadOnlyList<IGraphQlSchemaProvider> _providers;

    public GraphQlSchemaProvidersRegistry(
        UsersGraphQlSchemaProvider usersProvider,
        TasksGraphQlSchemaProvider tasksProvider)
    {
        // Order matters: User defined before Task extends it
        _providers = new List<IGraphQlSchemaProvider>
        {
            usersProvider,
            tasksProvider
        }.AsReadOnly();
    }

    public IReadOnlyList<IGraphQlSchemaProvider> GetAllModulesProviders() => _providers;

    public string GetCombinedSchema()
    {
        var baseSchema = @"
            schema {
                query: Query
                mutation: Mutation
            }
        ";

        var combined = ReadResource("TaskCSharp.Modules.GraphQl.schema.graphql") + "\n" + baseSchema;
        foreach (var provider in _providers)
        {
            combined += "\n" + provider.GetGraphQlFileContent();
        }
        return combined;
    }

    private static string ReadResource(string logicalName)
    {
        var assembly = typeof(GraphQlSchemaProvidersRegistry).Assembly;
        using var stream = assembly.GetManifestResourceStream(logicalName)
            ?? throw new InvalidOperationException($"Embedded resource not found: {logicalName}");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    public IReadOnlyDictionary<string, IFieldResolver> GetAllResolvers()
    {
        var dict = new Dictionary<string, IFieldResolver>();
        foreach (var provider in _providers)
        {
            foreach (var resolver in provider.GetControllerResolvers())
            {
                var key = resolver.Key;
                if (dict.ContainsKey(key))
                    throw new InvalidOperationException($"Duplicate resolver for field: {key}");
                dict[key] = resolver.Value;
            }
        }
        return dict;
    }
}