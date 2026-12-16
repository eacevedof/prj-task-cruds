using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Azure.Functions.Worker;

using TaskCSharp.Core.Config;
using TaskCSharp.Core.Infrastructure.Db;
using TaskCSharp.Core.Infrastructure.Global;
using TaskCSharp.Core.Domain.Rules;

using TaskCSharp.Modules.Users.Application.CreateUser;
using TaskCSharp.Modules.Users.Application.LogInUser;
using TaskCSharp.Modules.Users.Application.UpdateUser;
using TaskCSharp.Modules.Users.Application.DeleteUser;
using TaskCSharp.Modules.Users.Application.GetUser;
using TaskCSharp.Modules.Users.Application.ListUsers;
using TaskCSharp.Modules.Users.Application.RegenerateUserApiToken;
using TaskCSharp.Modules.Users.Application.AuthenticateUser;

using TaskCSharp.Modules.Tasks.Application.CreateTask;
using TaskCSharp.Modules.Tasks.Application.UpdateTask;
using TaskCSharp.Modules.Tasks.Application.DeleteTask;
using TaskCSharp.Modules.Tasks.Application.GetTask;
using TaskCSharp.Modules.Tasks.Application.SearchTasks;

using TaskCSharp.Modules.GraphQl.Application.ExecuteGraphQlQuery;
using TaskCSharp.Modules.GraphQl.Infrastructure.Providers;
using TaskCSharp.Modules.GraphQl.Infrastructure.Controllers;

using TaskCSharp.Modules.Users.Domain.Repositories;
using TaskCSharp.Modules.Users.Infrastructure.Controllers;
using TaskCSharp.Modules.Users.Infrastructure.Providers;
using TaskCSharp.Modules.Users.Infrastructure.Repositories;
using TaskCSharp.Modules.Tasks.Domain.Repositories;
using TaskCSharp.Modules.Tasks.Infrastructure.Controllers;
using TaskCSharp.Modules.Tasks.Infrastructure.Providers;
using TaskCSharp.Modules.Tasks.Infrastructure.Repositories;

using TaskCSharp.Modules.Mailer.Infrastructure.Mail;
using TaskCSharp.Core.Boot;
using TaskCSharp.Modules.Open.Infrastructure.Documentation;
using TaskCSharp.Modules.Open.Interface;
using Serilog;

// ─── Validate required env vars ───
Env.CheckRequiredAppEnvVarsOrFail();

// ─── Load DB context ───
ContextDto contextDto = ContextFinder.GetAuditInstanceByAppEnv();
if (contextDto is null)
    throw new Exception("LoadAuditContextIdByAppEnvOrFail: Context not found");

// ─── Register encoding provider for SQLite ───
System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

// ─── Configure Serilog ───
var appLogPath = Environment.GetEnvironmentVariable("APP_LOG_PATH") ?? "storage/logs";
Directory.CreateDirectory(appLogPath);
Serilog.Log.Logger = new Serilog.LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .CreateLogger();

var host = new HostBuilder()
    .ConfigureFunctionsWebApplication()
    .ConfigureAppConfiguration((context, config) =>
    {
        config.SetBasePath(Environment.CurrentDirectory)
              .AddJsonFile("local.settings.json", optional: true, reloadOnChange: true)
              .AddEnvironmentVariables();
    })
    .ConfigureServices(services =>
    {
        // ─── Core infrastructure ───
        services.AddSingleton<IDbConnectionFactory, SqliteConnectionFactory>();
        services.AddSingleton<GlobalState>();
        services.AddSingleton<EnvReader>();

        // Repositories
        services.AddSingleton<IUsersReaderSqliteRepository, UsersReaderSqliteRepository>();
        services.AddSingleton<IUsersWriterSqliteRepository, UsersWriterSqliteRepository>();
        services.AddSingleton<ITasksReaderSqliteRepository, TasksReaderSqliteRepository>();
        services.AddSingleton<ITasksWriterSqliteRepository, TasksWriterSqliteRepository>();

        // ─── Mailer ───
        services.AddSingleton<IMailer, SmtpMailer>();

        // ─── Devops / Migrations ───

        // ─── Users Application Services ───
        services.AddSingleton<CreateUserService>(sp => new CreateUserService(
            sp.GetRequiredService<IUsersReaderSqliteRepository>(),
            sp.GetRequiredService<IUsersWriterSqliteRepository>(),
            sp.GetRequiredService<GlobalState>().BcryptCost));
        services.AddSingleton<LogInUserService>();
        services.AddSingleton<AuthenticateUserService>();
        services.AddSingleton<UpdateUserService>();
        services.AddSingleton<DeleteUserService>();
        services.AddSingleton<GetUserService>();
        services.AddSingleton<ListUsersService>();
        services.AddSingleton<RegenerateUserApiTokenService>();

        // ─── Tasks Application Services ───
        services.AddSingleton<CreateTaskService>();
        services.AddSingleton<UpdateTaskService>();
        services.AddSingleton<DeleteTaskService>();
        services.AddSingleton<GetTaskService>();
        services.AddSingleton<SearchTasksService>();

        // ─── GraphQL Controllers (Users) ───
        services.AddSingleton<CreateUserGraphQlController>();
        services.AddSingleton<LogInUserGraphQlController>();
        services.AddSingleton<UpdateUserGraphQlController>();
        services.AddSingleton<DeleteUserGraphQlController>();
        services.AddSingleton<GetUserGraphQlController>();
        services.AddSingleton<ListUsersGraphQlController>();
        services.AddSingleton<RegenerateUserApiTokenGraphQlController>();

        // ─── GraphQL Controllers (Tasks) ───
        services.AddSingleton<CreateTaskGraphQlController>();
        services.AddSingleton<UpdateTaskGraphQlController>();
        services.AddSingleton<DeleteTaskGraphQlController>();
        services.AddSingleton<GetTaskGraphQlController>();
        services.AddSingleton<SearchTasksGraphQlController>();
        services.AddSingleton<SearchTasksByUserGraphQlController>();

        // ─── REST Controllers ───
        services.AddSingleton<LogInUserRestController>();

        // ─── GraphQL ───
        services.AddSingleton<UsersGraphQlSchemaProvider>();
        services.AddSingleton<TasksGraphQlSchemaProvider>();
        services.AddSingleton<ExecuteGraphQlQueryService>();
        services.AddSingleton<GraphQlSchemaProvidersRegistry>();
        services.AddSingleton<ExecuteGraphQlQueryController>();

        // ─── Documentation ───
        services.AddSingleton<DocumentationService>();

        // ─── HTTP Controllers ───
        services.AddSingleton<HealthController>();
        services.AddSingleton<DocumentationController>();
    })
    .ConfigureLogging(logging =>
    {
        logging.ClearProviders();
        logging.AddSerilog();
        logging.SetMinimumLevel(LogLevel.Information);
    })
    .Build();

host.Run();