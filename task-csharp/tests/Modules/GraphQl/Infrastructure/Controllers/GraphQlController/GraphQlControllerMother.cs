using TaskCSharp.Modules.GraphQl.Infrastructure.Controllers;
using TaskCSharp.Tests.TestCase;

namespace TaskCSharp.Tests.Modules.GraphQl.Infrastructure.Controllers.GraphQlController;

public static class GraphQlControllerMother
{
    public static ExecuteGraphQlQueryController GetControllerInstance() =>
        Bootstrap.GetRequiredService<ExecuteGraphQlQueryController>();
}
