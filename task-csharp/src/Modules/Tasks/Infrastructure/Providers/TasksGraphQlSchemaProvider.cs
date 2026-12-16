using GraphQL;
using GraphQL.Resolvers;
using System.Collections.Generic;
using TaskCSharp.Modules.Shared.GraphQl;
using TaskCSharp.Modules.Tasks.Infrastructure.Controllers;

namespace TaskCSharp.Modules.Tasks.Infrastructure.Providers;

/// <summary>
/// Tasks GraphQL schema provider (extends User type).
/// Mirrors Java/PHP: TasksGraphQlSchemaProvider
/// </summary>
public sealed class TasksGraphQlSchemaProvider : IGraphQlSchemaProvider
{
    private readonly CreateTaskGraphQlController _createTask;
    private readonly UpdateTaskGraphQlController _updateTask;
    private readonly DeleteTaskGraphQlController _deleteTask;
    private readonly GetTaskGraphQlController _getTask;
    private readonly SearchTasksGraphQlController _searchTasks;
    private readonly SearchTasksByUserGraphQlController _searchTasksByUser;

    public TasksGraphQlSchemaProvider(
        CreateTaskGraphQlController createTask,
        UpdateTaskGraphQlController updateTask,
        DeleteTaskGraphQlController deleteTask,
        GetTaskGraphQlController getTask,
        SearchTasksGraphQlController searchTasks,
        SearchTasksByUserGraphQlController searchTasksByUser)
    {
        _createTask = createTask;
        _updateTask = updateTask;
        _deleteTask = deleteTask;
        _getTask = getTask;
        _searchTasks = searchTasks;
        _searchTasksByUser = searchTasksByUser;
    }

    public string GetGraphQlFileContent() =>
        ReadResource("TaskCSharp.Modules.Tasks.tasks.graphql");

    public IReadOnlyDictionary<string, IFieldResolver> GetControllerResolvers() => new Dictionary<string, IFieldResolver>
    {
        ["Query.tasks"] = _searchTasks,
        ["Query.task"] = _getTask,
        ["Mutation.createTask"] = _createTask,
        ["Mutation.updateTask"] = _updateTask,
        ["Mutation.deleteTask"] = _deleteTask,
        ["User.tasks"] = _searchTasksByUser
    };

    public string GetTypeName() => "Task";

    private static string ReadResource(string logicalName)
    {
        var assembly = typeof(TasksGraphQlSchemaProvider).Assembly;
        using var stream = assembly.GetManifestResourceStream(logicalName)
            ?? throw new InvalidOperationException($"Embedded resource not found: {logicalName}");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
