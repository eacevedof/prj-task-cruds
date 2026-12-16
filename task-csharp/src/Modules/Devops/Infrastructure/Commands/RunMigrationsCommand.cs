using TaskCSharp.Modules.Devops.Application.RunMigrations;
using TaskCSharp.Modules.Shared.Infrastructure.Commands;
using TaskCSharp.Modules.Shared.Infrastructure.Traits;

namespace TaskCSharp.Modules.Devops.Infrastructure.Commands;

/// <summary>
/// bin/console run-migrations (make migrate).
/// Mirrors Java: modules.devops.infrastructure.commands.RunMigrationsCommand
/// </summary>
public sealed class RunMigrationsCommand : AbstractConsoleCommand
{
    private const string LOG_TITLE = "RunMigrationsCommand::run";
    private readonly RunMigrationsService _runMigrationsService;
    private readonly LogTrait _logTrait = LogTrait.GetInstance();

    public RunMigrationsCommand(IReadOnlyList<string> input, RunMigrationsService runMigrationsService)
        : base(input)
    {
        _runMigrationsService = runMigrationsService;
    }

    public override void Run()
    {
        _logTrait.LogDebugCli("start", LOG_TITLE);
        try
        {
            var runMigrationsResultDto = _runMigrationsService.Invoke(
                RunMigrationsDto.FromPrimitives(new Dictionary<string, object?>()));
            foreach (var message in runMigrationsResultDto.GetMessages())
                _logTrait.LogDebugCli(message, LOG_TITLE);
        }
        catch (Exception exception)
        {
            ExitWithUnexpectedError(exception, LOG_TITLE);
            return;
        }
        _logTrait.LogDebugCli("end", LOG_TITLE);
    }
}
