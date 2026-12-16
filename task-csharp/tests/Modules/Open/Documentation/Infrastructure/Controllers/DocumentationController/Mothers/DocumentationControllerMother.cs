using TaskCSharp.Modules.Open.Infrastructure.Documentation;
using TaskCSharp.Tests.TestCase;

namespace TaskCSharp.Tests.Modules.Open.Documentation.Infrastructure.Controllers.DocumentationController.Mothers;

public static class DocumentationControllerMother
{
    public static DocumentationService GetControllerInstance() =>
        Bootstrap.GetRequiredService<DocumentationService>();
}
