using System.Collections.Generic;

namespace TaskCSharp.Modules.Shared.Infrastructure.Traits;

public sealed class ErrorStackTrait
{
    public static ErrorStackTrait GetInstance() => new();

    public string GetErrorStackMessage(string title, IEnumerable<string> errorStack) =>
        title + ": " + string.Join("; ", errorStack);
}
