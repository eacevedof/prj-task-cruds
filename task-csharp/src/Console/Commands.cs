using Microsoft.Extensions.DependencyInjection;
using TaskCSharp.Console.Application;
using TaskCSharp.Modules.Devops.Infrastructure.Commands;
using TaskCSharp.Modules.Devops.Application.RunMigrations;
using TaskCSharp.Modules.Shared.Infrastructure.Commands;
using TaskCSharp.Modules.Users.Application.AuthenticateConsoleUser;
using TaskCSharp.Modules.Users.Application.CreateUser;
using TaskCSharp.Modules.Users.Application.UpdateUser;
using TaskCSharp.Modules.Users.Application.DeleteUser;
using TaskCSharp.Modules.Users.Application.GetUser;
using TaskCSharp.Modules.Users.Application.RegenerateUserApiToken;
using TaskCSharp.Modules.Users.Infrastructure.Commands;
using TaskCSharp.Modules.Users.Infrastructure.Traits;

namespace TaskCSharp.Console;

/// <summary>
/// Console command registry.
/// Mirrors task-java: console/Commands.java.
/// </summary>
public sealed class Commands
{
    public sealed record CommandConfig(
        Func<IReadOnlyList<string>, InterfaceConsole> Service,
        string Info,
        string Example);

    private readonly IServiceProvider _serviceProvider;

    private Commands(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public static Commands GetInstance(IServiceProvider serviceProvider) => new(serviceProvider);

    public IReadOnlyDictionary<string, CommandConfig> GetAll()
    {
        var commands = new Dictionary<string, CommandConfig>
        {
            ["help"] = new(
                input => new HelpCommand(input, this),
                "lista los comandos con un ejemplo de cada uno",
                ""),
            ["run-migrations"] = new(
                input => new RunMigrationsCommand(
                    input,
                    _serviceProvider.GetRequiredService<RunMigrationsService>()),
                "ejecuta los .sql pendientes de database/migrations (tabla migrations)",
                ""),
            ["user-create"] = new(
                input => new CreateUserCommand(
                    input,
                    _serviceProvider.GetRequiredService<CreateUserService>()),
                "alta de cuenta; imprime su api_token (solo esta vez)",
                "--user_name=ana.lopez --user_email=ana@example.com --password=<password>"),
            ["user-get"] = new(
                input => new GetUserCommand(
                    input,
                    _serviceProvider.GetRequiredService<GetUserService>(),
                    _serviceProvider.GetRequiredService<ConsoleAuthUserTrait>()),
                "detalle de una cuenta",
                "--user_uuid=<uuid>"),
            ["user-update"] = new(
                input => new UpdateUserCommand(
                    input,
                    _serviceProvider.GetRequiredService<UpdateUserService>(),
                    _serviceProvider.GetRequiredService<ConsoleAuthUserTrait>()),
                "reemplazo completo de nombre y email (los dos obligatorios)",
                "--user_uuid=<uuid> --user_name=ana.lopez --user_email=ana@example.com"),
            ["user-delete"] = new(
                input => new DeleteUserCommand(
                    input,
                    _serviceProvider.GetRequiredService<DeleteUserService>(),
                    _serviceProvider.GetRequiredService<ConsoleAuthUserTrait>()),
                "borrado fisico de la cuenta y sus tareas, sin confirmacion",
                "--user_uuid=<uuid>"),
            ["user-regenerate-api-token"] = new(
                input => new RegenerateUserApiTokenCommand(
                    input,
                    _serviceProvider.GetRequiredService<RegenerateUserApiTokenService>(),
                    _serviceProvider.GetRequiredService<ConsoleAuthUserTrait>()),
                "nuevo api_token; el anterior deja de valer",
                "--user_uuid=<uuid>")
        };
        return commands;
    }
}
