using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TaskCSharp.Console;
using TaskCSharp.Core.Config;
using TaskCSharp.Core.Infrastructure.Db;
using TaskCSharp.Core.Infrastructure.Global;
using TaskCSharp.Modules.Devops.Application.RunMigrations;
using TaskCSharp.Modules.Devops.Infrastructure.Repositories;
using TaskCSharp.Modules.Users.Application.AuthenticateConsoleUser;
using TaskCSharp.Modules.Users.Application.CreateUser;
using TaskCSharp.Modules.Users.Application.DeleteUser;
using TaskCSharp.Modules.Users.Application.RegenerateUserApiToken;
using TaskCSharp.Modules.Users.Application.GetUser;
using TaskCSharp.Modules.Users.Application.UpdateUser;
using TaskCSharp.Modules.Users.Domain.Repositories;
using TaskCSharp.Modules.Shared.Infrastructure.Commands;
using TaskCSharp.Modules.Users.Infrastructure.Repositories;
using TaskCSharp.Modules.Users.Infrastructure.Traits;

var services = new ServiceCollection();

var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("local.settings.json", optional: true)
    .AddEnvironmentVariables()
    .Build();

services.AddSingleton<IConfiguration>(configuration);
services.AddSingleton<IDbConnectionFactory, SqliteConnectionFactory>();
services.AddSingleton<GlobalState>();
services.AddSingleton<EnvReader>();
services.AddSingleton<RunMigrationsReaderSqliteRepository>();
services.AddSingleton<RunMigrationsWriterSqliteRepository>();
services.AddSingleton<RunMigrationsService>();
services.AddSingleton<IUsersReaderSqliteRepository, UsersReaderSqliteRepository>();
services.AddSingleton<IUsersWriterSqliteRepository, UsersWriterSqliteRepository>();
services.AddSingleton<AuthenticateConsoleUserService>();
services.AddSingleton<ConsoleAuthUserTrait>();
services.AddSingleton<CreateUserService>(serviceProvider => new CreateUserService(
    serviceProvider.GetRequiredService<IUsersReaderSqliteRepository>(),
    serviceProvider.GetRequiredService<IUsersWriterSqliteRepository>(),
    serviceProvider.GetRequiredService<GlobalState>().BcryptCost));
services.AddSingleton<UpdateUserService>();
services.AddSingleton<DeleteUserService>();
services.AddSingleton<GetUserService>();
services.AddSingleton<RegenerateUserApiTokenService>();

var serviceProvider = services.BuildServiceProvider();

Env.CheckRequiredAppEnvVarsOrFail();

var argv = new List<string> { "bin/console" };
argv.AddRange(args);

try
{
    return ConsoleMain.GetInstance(argv, serviceProvider).Run();
}
catch (Exception exception)
{
    System.Console.Error.WriteLine(exception.Message);
    return CliExitCodeEnum.DOMAIN_ERROR;
}
