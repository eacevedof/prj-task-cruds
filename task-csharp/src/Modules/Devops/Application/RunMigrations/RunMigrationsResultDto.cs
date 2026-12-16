using System.Collections.Generic;

namespace TaskCSharp.Modules.Devops.Application.RunMigrations;

public sealed class RunMigrationsResultDto
{
    public List<string> Messages { get; private set; } = [];

    private RunMigrationsResultDto() { }

    public static RunMigrationsResultDto FromPrimitives(IDictionary<string, object?> primitives)
    {
        var runMigrationsResultDto = new RunMigrationsResultDto();
        if (primitives.TryGetValue("messages", out var rawMessages) &&
            rawMessages is IEnumerable<object?> messageValues)
        {
            foreach (var message in messageValues)
            {
                if (message is string stringMessage)
                    runMigrationsResultDto.Messages.Add(stringMessage.Trim());
            }
        }
        return runMigrationsResultDto;
    }

    public static RunMigrationsResultDto FromMessages(IEnumerable<string> messages) =>
        FromPrimitives(new Dictionary<string, object?>
        {
            ["messages"] = messages.ToList()
        });

    public IReadOnlyList<string> GetMessages() => Messages;
}
