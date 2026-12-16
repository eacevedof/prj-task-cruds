using System.Text.Json;
using TaskCSharp.Core.Domain.Rules;
using TaskCSharp.Modules.Shared.GraphQl;
using TaskCSharp.Modules.Shared.Infrastructure.Traits;

namespace TaskCSharp.Modules.Shared.Infrastructure.Commands;

/// <summary>
/// Base console command: reads --key=value, prints result JSON to stdout and domain/infrastructure errors to stderr.
/// </summary>
public abstract class AbstractConsoleCommand : InterfaceConsole
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    protected readonly IReadOnlyList<string> Input;
    protected readonly CliColorTrait CliColorTrait;

    protected AbstractConsoleCommand(IReadOnlyList<string> input)
    {
        Input = input;
        CliColorTrait = CliColorTrait.GetInstance();
    }

    public abstract void Run();

    protected string GetOptionValue(string optionName)
    {
        var optionPrefix = $"--{optionName}=";
        foreach (var argument in Input)
        {
            if (argument.StartsWith(optionPrefix, StringComparison.Ordinal))
                return argument[optionPrefix.Length..];
        }
        return "";
    }

    protected static void PrintResult(IDictionary<string, object?> result)
    {
        Console.WriteLine(JsonSerializer.Serialize(result, JsonOptions));
        Console.Out.Flush();
    }

    protected void ExitWithDomainError(AppException exception)
    {
        PrintErrors(MapErrorCode(exception), new[] { exception.Message });
        Environment.ExitCode = CliExitCodeEnum.DOMAIN_ERROR;
    }

    protected void ExitWithUnexpectedError(Exception exception, string logTitle)
    {
        var logTrait = LogTrait.GetInstance();
        logTrait.LogException(exception, logTitle);
        logTrait.LogDebugCli(exception.Message, logTitle);
        PrintErrors(
            GraphQlErrorCodeEnum.INTERNAL_SERVER_ERROR,
            new[] { GraphQlEnum.MESSAGE_UNEXPECTED_ERROR });
        Environment.ExitCode = CliExitCodeEnum.INFRASTRUCTURE_ERROR;
    }

    private void PrintErrors(int code, IEnumerable<string> errors)
    {
        Console.Error.WriteLine(CliColorTrait.GetRed($"Error ({code}):"));
        foreach (var error in errors)
            Console.Error.WriteLine(CliColorTrait.GetRed($"  - {error}"));
        Console.Error.Flush();
    }

    private static int MapErrorCode(AppException appException)
    {
        if (!appException.IsClientAware)
            return GraphQlErrorCodeEnum.INTERNAL_SERVER_ERROR;

        return appException.Code switch
        {
            GraphQlErrorCodeEnum.CODE_UNAUTHORIZED => GraphQlErrorCodeEnum.UNAUTHORIZED,
            GraphQlErrorCodeEnum.CODE_INVALID_CREDENTIALS => GraphQlErrorCodeEnum.UNAUTHORIZED,
            GraphQlErrorCodeEnum.CODE_USER_NO_PASSWORD => GraphQlErrorCodeEnum.UNAUTHORIZED,
            GraphQlErrorCodeEnum.CODE_FORBIDDEN => GraphQlErrorCodeEnum.FORBIDDEN,
            GraphQlErrorCodeEnum.CODE_USER_NOT_FOUND => GraphQlErrorCodeEnum.NOT_FOUND,
            GraphQlErrorCodeEnum.CODE_TASK_NOT_FOUND => GraphQlErrorCodeEnum.NOT_FOUND,
            GraphQlErrorCodeEnum.CODE_NOT_FOUND => GraphQlErrorCodeEnum.NOT_FOUND,
            GraphQlErrorCodeEnum.CODE_USER_NAME_OR_EMAIL_EXISTS => GraphQlErrorCodeEnum.CONFLICT,
            GraphQlErrorCodeEnum.CODE_CONFLICT => GraphQlErrorCodeEnum.CONFLICT,
            GraphQlErrorCodeEnum.CODE_VALIDATION_ERROR => GraphQlErrorCodeEnum.BAD_REQUEST,
            _ => GraphQlErrorCodeEnum.BAD_REQUEST
        };
    }
}
