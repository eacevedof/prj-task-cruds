namespace TaskCSharp.Modules.Shared.Infrastructure.Traits;

/// <summary>
/// ANSI color helpers for CLI output.
/// </summary>
public sealed class CliColorTrait
{
    private const string RESET = "\u001b[0m";
    private const string RED = "\u001b[31m";
    private const string GREEN = "\u001b[32m";
    private const string YELLOW = "\u001b[33m";
    private const string BLUE = "\u001b[34m";

    public static CliColorTrait GetInstance() => new();

    public string GetRed(string text) => $"{RED}{text}{RESET}";
    public string GetGreen(string text) => $"{GREEN}{text}{RESET}";
    public string GetYellow(string text) => $"{YELLOW}{text}{RESET}";
    public void EchoBlue(string text) => Console.WriteLine($"{BLUE}{text}{RESET}");
}
