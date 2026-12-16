using TaskCSharp.Tests.TestCase;

namespace TaskCSharp.Tests.Modules.Users.Infrastructure.Controllers.LogInUserRestController.Mothers;

public static class LogInUserRestControllerMother
{
    public static global::TaskCSharp.Modules.Users.Infrastructure.Controllers.LogInUserRestController GetControllerInstance() =>
        Bootstrap.GetRequiredService<global::TaskCSharp.Modules.Users.Infrastructure.Controllers.LogInUserRestController>();
}
