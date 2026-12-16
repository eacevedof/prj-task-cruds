using GraphQL;
using GraphQL.Resolvers;
using System.Collections.Generic;
using System.Reflection;
using TaskCSharp.Modules.Shared.GraphQl;
using TaskCSharp.Modules.Users.Infrastructure.Controllers;

namespace TaskCSharp.Modules.Users.Infrastructure.Providers;

/// <summary>
/// Users GraphQL schema provider.
/// Mirrors Java/PHP: UsersGraphQlSchemaProvider
/// </summary>
public sealed class UsersGraphQlSchemaProvider : IGraphQlSchemaProvider
{
    public const string TYPE_USER = "User";
    private readonly CreateUserGraphQlController _createUser;
    private readonly LogInUserGraphQlController _logInUser;
    private readonly UpdateUserGraphQlController _updateUser;
    private readonly DeleteUserGraphQlController _deleteUser;
    private readonly RegenerateUserApiTokenGraphQlController _regenerateApiToken;
    private readonly GetUserGraphQlController _getUser;
    private readonly ListUsersGraphQlController _listUsers;

    public UsersGraphQlSchemaProvider(
        CreateUserGraphQlController createUser,
        LogInUserGraphQlController logInUser,
        UpdateUserGraphQlController updateUser,
        DeleteUserGraphQlController deleteUser,
        RegenerateUserApiTokenGraphQlController regenerateApiToken,
        GetUserGraphQlController getUser,
        ListUsersGraphQlController listUsers)
    {
        _createUser = createUser;
        _logInUser = logInUser;
        _updateUser = updateUser;
        _deleteUser = deleteUser;
        _regenerateApiToken = regenerateApiToken;
        _getUser = getUser;
        _listUsers = listUsers;
    }

    public string GetGraphQlFileContent() =>
        ReadResource("TaskCSharp.Modules.Users.users.graphql");

    public IReadOnlyDictionary<string, IFieldResolver> GetControllerResolvers() => new Dictionary<string, IFieldResolver>
    {
        ["Query.users"] = _listUsers,
        ["Query.user"] = _getUser,
        ["Mutation.createUser"] = _createUser,
        ["Mutation.logIn"] = _logInUser,
        ["Mutation.updateUser"] = _updateUser,
        ["Mutation.deleteUser"] = _deleteUser,
        ["Mutation.regenerateApiToken"] = _regenerateApiToken
    };

    public string GetTypeName() => TYPE_USER;

    internal static string ReadResource(string logicalName)
    {
        var assembly = typeof(UsersGraphQlSchemaProvider).Assembly;
        using var stream = assembly.GetManifestResourceStream(logicalName)
            ?? throw new InvalidOperationException($"Embedded resource not found: {logicalName}");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
