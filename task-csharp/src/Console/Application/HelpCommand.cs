using System.Text;
using TaskCSharp.Console;
using TaskCSharp.Modules.Shared.Infrastructure.Commands;

namespace TaskCSharp.Console.Application;

/// <summary>
/// bin/console help (or no alias): lists commands with an example.
/// </summary>
public sealed class HelpCommand : AbstractConsoleCommand
{
    private readonly Commands _commands;

    public HelpCommand(IReadOnlyList<string> input, Commands commands) : base(input)
    {
        _commands = commands;
    }

    public override void Run()
    {
        var lines = new StringBuilder();
        var index = 1;
        foreach (var command in _commands.GetAll())
        {
            var info = string.IsNullOrEmpty(command.Value.Info) ? "" : $"\n\t{command.Value.Info}";
            var call = $"bin/console {command.Key} {command.Value.Example}".Trim();
            lines.Append($"\n({index}) {CliColorTrait.GetGreen(command.Key)}:{info}\n\t{CliColorTrait.GetYellow(call)}");
            index++;
        }
        CliColorTrait.EchoBlue("help menu");
        System.Console.WriteLine(lines);
        System.Console.Out.Flush();
    }
}
