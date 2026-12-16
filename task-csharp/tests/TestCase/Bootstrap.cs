using System.Collections.Generic;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TaskCSharp.Core.Domain.Rules;
using TaskCSharp.Core.Infrastructure.Db;
using TaskCSharp.Core.Infrastructure.Global;
using TaskCSharp.Modules.Devops.Application.RunMigrations;
using TaskCSharp.Modules.Devops.Infrastructure.Repositories;
using TaskCSharp.Modules.GraphQl.Application.ExecuteGraphQlQuery;
using TaskCSharp.Modules.GraphQl.Infrastructure.Controllers;
using TaskCSharp.Modules.GraphQl.Infrastructure.Providers;
using TaskCSharp.Modules.Open.Infrastructure.Documentation;
using TaskCSharp.Modules.Tasks.Application.CreateTask;
using TaskCSharp.Modules.Tasks.Application.DeleteTask;
using TaskCSharp.Modules.Tasks.Application.GetTask;
using TaskCSharp.Modules.Tasks.Application.SearchTasks;
using TaskCSharp.Modules.Tasks.Application.UpdateTask;
using TaskCSharp.Modules.Tasks.Domain.Repositories;
using TaskCSharp.Modules.Tasks.Infrastructure.Controllers;
using TaskCSharp.Modules.Tasks.Infrastructure.Providers;
using TaskCSharp.Modules.Tasks.Infrastructure.Repositories;
using TaskCSharp.Modules.Users.Application.AuthenticateUser;
using TaskCSharp.Modules.Users.Application.CreateUser;
using TaskCSharp.Modules.Users.Application.DeleteUser;
using TaskCSharp.Modules.Users.Application.GetUser;
using TaskCSharp.Modules.Users.Application.ListUsers;
using TaskCSharp.Modules.Users.Application.LogInUser;
using TaskCSharp.Modules.Users.Application.RegenerateUserApiToken;
using TaskCSharp.Modules.Users.Application.UpdateUser;
using TaskCSharp.Modules.Users.Domain.Repositories;
using TaskCSharp.Modules.Users.Infrastructure.Controllers;
using TaskCSharp.Modules.Users.Infrastructure.Providers;
using TaskCSharp.Modules.Users.Infrastructure.Repositories;
using TaskCSharp.Tests.Modules.Shared.Infrastructure.Repositories;

namespace TaskCSharp.Tests.TestCase;

/// <summary>
/// Test bootstrap: fresh SQLite DB + fixtures per test class.
/// Mirrors Java: testcase.Bootstrap
/// </summary>
public static class Bootstrap
{
    public static IServiceProvider Provider { get; private set; } = null!;
    private static string _currentDbPath = "";

    public static void RunWithTestDb(string testDbName)
    {
        var dbDirectory = Path.Combine(Path.GetTempPath(), "task-csharp-tests");
        Directory.CreateDirectory(dbDirectory);
        var dbPath = Path.Combine(dbDirectory, $"task_cruds_test-{testDbName}.sqlite");
        _currentDbPath = dbPath;
        foreach (var suffix in new[] { "", "-journal", "-wal", "-shm" })
            File.Delete(dbPath + suffix);
        BuildProvider(dbPath);
        Provider.GetRequiredService<RunMigrationsService>().Invoke(
            RunMigrationsDto.FromPrimitives(new Dictionary<string, object?>()));
        new FixturesRawRepositoryMock(Provider.GetRequiredService<IDbConnectionFactory>()).InsertFixtures();
    }

    public static void RunWithoutDb()
    {
        var dbDirectory = Path.Combine(Path.GetTempPath(), "task-csharp-tests");
        Directory.CreateDirectory(dbDirectory);
        var dbPath = Path.Combine(dbDirectory, "task_cruds_test-nodb.sqlite");
        _currentDbPath = dbPath;
        foreach (var suffix in new[] { "", "-journal", "-wal", "-shm" })
            File.Delete(dbPath + suffix);
        BuildProvider(dbPath);
    }

    public static T GetRequiredService<T>() where T : notnull => Provider.GetRequiredService<T>();

    private static void BuildProvider(string dbPath)
    {
        var logsPath = Path.Combine(Path.GetTempPath(), "task-csharp-tests", "logs");
        Environment.SetEnvironmentVariable("APP_LOG_PATH", logsPath);

        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["APP_ENV"] = "test",
                ["APP_BASE_URL"] = "http://localhost:9900",
                ["DB_PATH"] = dbPath,
                ["JWT_SECRET"] = "dev-secret-change-in-production-min-32-chars-long",
                ["JWT_ISSUER"] = "task-csharp",
                ["JWT_AUDIENCE"] = "task-csharp",
                ["JWT_EXPIRY_MINUTES"] = "60",
                ["BCRYPT_COST"] = "12",
                ["SENDMAIL_PATH"] = "/usr/sbin/sendmail",
                ["MAIL_FROM"] = "noreply@task-csharp.test",
                ["MAIL_SMTP_HOST"] = "localhost",
                ["MAIL_SMTP_PORT"] = "1025",
                ["MAIL_SMTP_USER"] = "",
                ["MAIL_SMTP_PASS"] = "",
                ["CORS_ALLOWED_ORIGINS"] = "http://localhost:9200"
            })
            .Build();

        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(config);
        services.AddLogging();
        services.AddSingleton<IDbConnectionFactory, SqliteConnectionFactory>();
        services.AddSingleton<GlobalState>();
        services.AddSingleton<EnvReader>();

        services.AddSingleton<RunMigrationsReaderSqliteRepository>();
        services.AddSingleton<RunMigrationsWriterSqliteRepository>();
        services.AddSingleton<RunMigrationsService>();

        services.AddSingleton<IUsersReaderSqliteRepository, UsersReaderSqliteRepository>();
        services.AddSingleton<IUsersWriterSqliteRepository, UsersWriterSqliteRepository>();
        services.AddSingleton<ITasksReaderSqliteRepository, TasksReaderSqliteRepository>();
        services.AddSingleton<ITasksWriterSqliteRepository, TasksWriterSqliteRepository>();

        services.AddSingleton<CreateUserService>(sp => new CreateUserService(
            sp.GetRequiredService<IUsersReaderSqliteRepository>(),
            sp.GetRequiredService<IUsersWriterSqliteRepository>(),
            sp.GetRequiredService<GlobalState>().BcryptCost));
        services.AddSingleton<AuthenticateUserService>();
        services.AddSingleton<LogInUserService>();
        services.AddSingleton<UpdateUserService>();
        services.AddSingleton<DeleteUserService>();
        services.AddSingleton<GetUserService>();
        services.AddSingleton<ListUsersService>();
        services.AddSingleton<RegenerateUserApiTokenService>();

        services.AddSingleton<CreateTaskService>();
        services.AddSingleton<UpdateTaskService>();
        services.AddSingleton<DeleteTaskService>();
        services.AddSingleton<GetTaskService>();
        services.AddSingleton<SearchTasksService>();

        services.AddSingleton<CreateUserGraphQlController>();
        services.AddSingleton<LogInUserGraphQlController>();
        services.AddSingleton<UpdateUserGraphQlController>();
        services.AddSingleton<DeleteUserGraphQlController>();
        services.AddSingleton<GetUserGraphQlController>();
        services.AddSingleton<ListUsersGraphQlController>();
        services.AddSingleton<RegenerateUserApiTokenGraphQlController>();

        services.AddSingleton<CreateTaskGraphQlController>();
        services.AddSingleton<UpdateTaskGraphQlController>();
        services.AddSingleton<DeleteTaskGraphQlController>();
        services.AddSingleton<GetTaskGraphQlController>();
        services.AddSingleton<SearchTasksGraphQlController>();
        services.AddSingleton<SearchTasksByUserGraphQlController>();

        services.AddSingleton<LogInUserRestController>();

        services.AddSingleton<UsersGraphQlSchemaProvider>();
        services.AddSingleton<TasksGraphQlSchemaProvider>();
        services.AddSingleton<GraphQlSchemaProvidersRegistry>();
        services.AddSingleton<ExecuteGraphQlQueryService>();
        services.AddSingleton<ExecuteGraphQlQueryController>();

        services.AddSingleton<DocumentationService>();

        Provider = services.BuildServiceProvider();
    }
}
