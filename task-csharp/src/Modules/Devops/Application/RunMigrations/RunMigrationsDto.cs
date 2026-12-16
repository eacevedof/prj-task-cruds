using System.Collections.Generic;

namespace TaskCSharp.Modules.Devops.Application.RunMigrations;

public sealed class RunMigrationsDto
{
    private RunMigrationsDto() { }

    public static RunMigrationsDto FromPrimitives(IDictionary<string, object?> primitives)
    {
        _ = primitives;
        return new RunMigrationsDto();
    }
}
