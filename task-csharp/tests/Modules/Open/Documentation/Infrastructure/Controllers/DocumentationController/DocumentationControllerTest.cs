using TaskCSharp.Modules.Open.Infrastructure.Documentation;
using TaskCSharp.Modules.Shared.Domain.Enums;
using TaskCSharp.Tests.Modules.Open.Documentation.Infrastructure.Controllers.DocumentationController.Mothers;
using TaskCSharp.Tests.TestCase;
using Xunit;

namespace TaskCSharp.Tests.Modules.Open.Documentation.Infrastructure.Controllers.DocumentationController;

/// <summary>
/// Documentation is public and comes from the .md files: no token, no unreplaced placeholders.
/// Mirrors Java: DocumentationControllerTest
/// </summary>
public sealed class DocumentationControllerTest : AbstractTestCase
{
    private const string UNREPLACED_PLACEHOLDER = "{{";

    static DocumentationControllerTest()
    {
        Bootstrap.RunWithoutDb();
    }

    [Fact]
    public void TestOkAsSuccessByDocumentationWithoutToken()
    {
        var documentationService = DocumentationControllerMother.GetControllerInstance();
        var html = documentationService.GetDocumentation();
        AssertStringNotContainsString(UNREPLACED_PLACEHOLDER, html);
        AssertStringContainsString(documentationService.GetAppVersion(), html);
        AssertStringContainsString("<table class=\"md-table\">", html);
    }

    [Fact]
    public void TestOkAsSuccessByChangelogWithoutToken()
    {
        var documentationService = DocumentationControllerMother.GetControllerInstance();
        var html = documentationService.GetChangelog();
        AssertStringNotContainsString(UNREPLACED_PLACEHOLDER, html);
        AssertStringContainsString("id=\"" + documentationService.GetAppVersion() + "\"", html);
    }
}
