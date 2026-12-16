using System.Reflection;
using TaskCSharp.Core.Infrastructure.Global;
using TaskCSharp.Modules.Shared.Infrastructure.Components.Markdown;

namespace TaskCSharp.Modules.Open.Infrastructure.Documentation;

/// <summary>
/// Documentation service: renders the embedded markdown files to HTML.
/// Mirrors PHP: DocumentationService/View
/// </summary>
public sealed class DocumentationService
{
    private const string CssPath = "/assets/Modules/Documentation/Css/documentation.css";
    private const string JsPath = "/assets/Modules/Documentation/Js/documentation.js";

    private readonly Markdowner _markdowner = new();
    private readonly string _appVersion;
    private readonly string _appVersionUpdate;
    private readonly string _appBaseUrl;

    public DocumentationService(GlobalState globalState)
    {
        _appVersion = globalState.AppVersion;
        _appVersionUpdate = globalState.AppVersionUpdate;
        _appBaseUrl = globalState.AppBaseUrl;
    }

    public string GetAppVersion() => _appVersion;

    public string GetAppVersionUpdate() => _appVersionUpdate;

    public string GetDocumentation() => BuildHtmlPage(
        "Task C# CRUD API",
        RenderMarkdown(ReadResource("TaskCSharp.Modules.Open.documentation.md")));

    public string GetChangelog() => BuildHtmlPage(
        "Task C# CRUD API - changelog",
        RenderMarkdown(ReadResource("TaskCSharp.Modules.Open.changelog.md")));

    public string GetDocumentationCss() => ReadResource("TaskCSharp.Modules.Open.documentation.css");

    public string GetDocumentationJs() => ReadResource("TaskCSharp.Modules.Open.documentation.js");

    private string RenderMarkdown(string markdown)
    {
        markdown = markdown
            .Replace("{{appVersion}}", _appVersion)
            .Replace("{{appVersionUpdate}}", _appVersionUpdate)
            .Replace("{{appBaseUrl}}", _appBaseUrl);
        return _markdowner.GetHtmlFromMarkdown(markdown);
    }

    private static string BuildHtmlPage(string title, string htmlBody)
    {
        var escapedTitle = title
            .Replace("&", "&amp;")
            .Replace("<", "&lt;")
            .Replace(">", "&gt;")
            .Replace("\"", "&quot;")
            .Replace("'", "&#039;");
        return $"""
<!DOCTYPE html>
<html lang="en">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>{escapedTitle}</title>
<link rel="stylesheet" href="{CssPath}">
</head>
<body>
{htmlBody}
<script src="{JsPath}"></script>
</body>
</html>
""";
    }

    private static string ReadResource(string logicalName)
    {
        var assembly = typeof(DocumentationService).Assembly;
        using var stream = assembly.GetManifestResourceStream(logicalName)
            ?? throw new InvalidOperationException($"Embedded resource not found: {logicalName}");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
