using TaskCSharp.Console.Application;
using TaskCSharp.Modules.Shared.Infrastructure.Commands;

namespace TaskCSharp.Console;

/// <summary>
/// Console dispatcher: bin/console &lt;alias&gt; --key=value ...
/// </summary>
public sealed class ConsoleMain
{
    private readonly IReadOnlyList<string> _argv;
    private readonly Commands _commands;

    private ConsoleMain(IReadOnlyList<string> argv, Commands commands)
    {
        _argv = argv;
        _commands = commands;
    }

    public static ConsoleMain GetInstance(IReadOnlyList<string> argv, IServiceProvider serviceProvider) =>
        new(argv, Commands.GetInstance(serviceProvider));

    public int Run()
    {
        var alias = _argv.Count > 1 ? _argv[1].Trim() : "";
        if (alias.Length == 0)
            alias = "help";

        var commands = _commands.GetAll();
        if (!commands.TryGetValue(alias, out var commandConfig))
            throw new ArgumentException($"no class found for cmd {alias}");

        IReadOnlyList<string> input = _argv.Count > 2 ? _argv.Skip(2).ToList() : new List<string>();
        InterfaceConsole command = commandConfig.Service(input);
        command.Run();
        return Environment.ExitCode;
    }
}
