using System.Collections.Generic;
using System.Reflection;
using TaskCSharp.Modules.Shared.Infrastructure.Components.Html;

namespace TaskCSharp.Modules.Shared.Infrastructure.Views;

/// <summary>
/// HTML page skeleton for documentation views rendered from .md.
/// Mirrors Java: modules.shared.infrastructure.views.AbstractView
/// </summary>
public abstract class AbstractView
{
    private const string CSS_PATH = "/assets/Modules/Documentation/Css/documentation.css";
    private const string JS_PATH = "/assets/Modules/Documentation/Js/documentation.js";

    protected static string GetHtmlPage(string title, string htmlBody)
    {
        var escapedTitle = HtmlEscaper.GetInstance().GetEscapedHtml(title);
        return string.Join("\n",
            "<!DOCTYPE html>",
            "<html lang=\"en\">",
            "<head>",
            "<meta charset=\"utf-8\">",
            "<meta name=\"viewport\" content=\"width=device-width, initial-scale=1\">",
            "<title>" + escapedTitle + "</title>",
            "<link rel=\"stylesheet\" href=\"" + CSS_PATH + "\">",
            "</head>",
            "<body>",
            htmlBody,
            "<script src=\"" + JS_PATH + "\"></script>",
            "</body>",
            "</html>");
    }

    protected static string GetReplacedContent(string content, Dictionary<string, string> toReplace)
    {
        foreach (var (key, value) in toReplace)
            content = content.Replace(key, value);
        return content;
    }

    protected string GetViewContent(string fileName, Assembly? assembly = null)
    {
        assembly ??= GetType().Assembly;
        using var stream = assembly.GetManifestResourceStream(fileName)
            ?? throw new InvalidOperationException("view not found: " + fileName);
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
