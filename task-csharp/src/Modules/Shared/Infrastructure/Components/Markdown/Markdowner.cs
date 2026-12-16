using System.Text;
using System.Text.RegularExpressions;

namespace TaskCSharp.Modules.Shared.Infrastructure.Components.Markdown;

/// <summary>
/// Markdown to HTML renderer without external dependencies.
/// Mirrors PHP/Rust Markdowner.
/// </summary>
public sealed class Markdowner
{
    private const string CodeBlockPlaceholder = "XZCODEBLOCKX{0}XPLACEHOLDERX";
    private const string InlineCodePlaceholder = "XZINLINECODEX{0}XPLACEHOLDERX";
    private static readonly string[] BlockTagPrefixes = ["<h", "<ul>", "<ol>", "<pre>", "<blockquote>", "<hr>", "<table"];

    private readonly List<string> _preAndCodeBlocks = [];
    private readonly List<string> _inlineCodeBlocks = [];

    public string GetHtmlFromMarkdown(string markdown)
    {
        _preAndCodeBlocks.Clear();
        _inlineCodeBlocks.Clear();

        var html = GetWithCodePlaceholders(markdown.Replace("\r\n", "\n"));
        html = GetImgTags(html);
        html = GetATags(html);
        html = GetHTags(html);
        html = GetTextFormattingTags(html);
        html = GetBlockquoteTags(html);
        html = GetHrTags(html);
        html = GetListTags(html);
        html = GetWithCodeRestored(html);
        html = GetTableTags(html);
        return GetPTags(html);
    }

    private string GetWithCodePlaceholders(string markdown)
    {
        markdown = Regex.Replace(markdown, "```(\\w*)\\n?([\\s\\S]*?)```", match =>
        {
            var language = string.IsNullOrEmpty(match.Groups[1].Value) ? "" : $" class=\"language-{match.Groups[1].Value}\"";
            _preAndCodeBlocks.Add($"<pre><code{language}>{GetEscapedHtml(match.Groups[2].Value)}</code></pre>");
            return string.Format(CodeBlockPlaceholder, _preAndCodeBlocks.Count - 1);
        });

        return Regex.Replace(markdown, "`([^`\\n]+)`", match =>
        {
            _inlineCodeBlocks.Add($"<code>{GetEscapedHtml(match.Groups[1].Value)}</code>");
            return string.Format(InlineCodePlaceholder, _inlineCodeBlocks.Count - 1);
        });
    }

    private static string GetEscapedHtml(string code) => code
        .Replace("&", "&amp;")
        .Replace("<", "&lt;")
        .Replace(">", "&gt;")
        .Replace("\"", "&quot;")
        .Replace("'", "&#039;");

    private static string GetImgTags(string html) =>
        Regex.Replace(html, "!\\[([^\\]]*)\\]\\(([^)]+)\\)", "<img alt=\"$1\" src=\"$2\">");

    private static string GetATags(string html) =>
        Regex.Replace(html, "\\[([^\\]]+)\\]\\(([^)]+)\\)", "<a href=\"$2\">$1</a>");

    private static string GetHTags(string html) =>
        Regex.Replace(html, "^(#{1,6})\\s+(.*)$", match =>
        {
            var level = match.Groups[1].Value.Length;
            return $"<h{level} id=\"{GetAnchorId(match.Groups[2].Value)}\">{match.Groups[2].Value}</h{level}>";
        }, RegexOptions.Multiline);

    private static string GetAnchorId(string title)
    {
        var anchorId = Regex.Replace(title, "<[^>]*>", "").ToLowerInvariant();
        anchorId = Regex.Replace(anchorId, "[^\\p{L}\\p{N}.]+", "-");
        return anchorId.Trim('-', '.');
    }

    private static string GetTextFormattingTags(string html)
    {
        html = Regex.Replace(html, "\\*\\*\\*([^*\\n]+)\\*\\*\\*", "<strong><em>$1</em></strong>");
        html = Regex.Replace(html, "___([^_\\n]+)___", "<strong><em>$1</em></strong>");
        html = Regex.Replace(html, "\\*\\*([^*\\n]+)\\*\\*", "<strong>$1</strong>");
        html = Regex.Replace(html, "(?<!_)__([^_\\n]+)__(?!_)", "<strong>$1</strong>");
        html = Regex.Replace(html, "(?<!\\*)\\*([^*\\n]+)\\*(?!\\*)", "<em>$1</em>");
        html = Regex.Replace(html, "(?<![\\w_])_([^_\\n]+)_(?![\\w_])", "<em>$1</em>");
        html = Regex.Replace(html, "~~([^~\\n]+)~~", "<del>$1</del>");
        return html;
    }

    private static string GetBlockquoteTags(string html) =>
        Regex.Replace(html, "^> (.*)$", "<blockquote>$1</blockquote>", RegexOptions.Multiline);

    private static string GetHrTags(string html) =>
        Regex.Replace(html, "^(---|\\*\\*\\*|___)\\s*$", "<hr>", RegexOptions.Multiline);

    private static string GetListTags(string html)
    {
        var listLines = new List<string>();
        var openListTag = "";
        foreach (var line in html.Split('\n'))
        {
            var ulMatch = Regex.Match(line, "^\\s*[-*+]\\s+(.*)$");
            var olMatch = Regex.Match(line, "^\\s*\\d+\\.\\s+(.*)$");
            var listTag = ulMatch.Success ? "ul" : olMatch.Success ? "ol" : "";
            var item = ulMatch.Success ? ulMatch.Groups[1].Value : olMatch.Success ? olMatch.Groups[1].Value : "";

            if (!string.IsNullOrEmpty(openListTag) && listTag != openListTag)
            {
                listLines.Add($"</{openListTag}>");
                openListTag = "";
            }
            if (string.IsNullOrEmpty(listTag))
            {
                if (!string.IsNullOrWhiteSpace(line)) listLines.Add(line);
                continue;
            }
            if (string.IsNullOrEmpty(openListTag))
            {
                listLines.Add($"<{listTag}>");
                openListTag = listTag;
            }
            listLines.Add($"<li>{item}</li>");
        }
        if (!string.IsNullOrEmpty(openListTag)) listLines.Add($"</{openListTag}>");
        return string.Join("\n", listLines);
    }

    private string GetWithCodeRestored(string html)
    {
        for (var i = 0; i < _inlineCodeBlocks.Count; i++)
            html = html.Replace(string.Format(InlineCodePlaceholder, i), _inlineCodeBlocks[i]);
        for (var i = 0; i < _preAndCodeBlocks.Count; i++)
            html = html.Replace(string.Format(CodeBlockPlaceholder, i), _preAndCodeBlocks[i]);
        return html;
    }

    private static string GetTableTags(string html)
    {
        var lines = html.Split('\n');
        var tableLines = new List<string>();
        var i = 0;
        while (i < lines.Length)
        {
            var line = lines[i].Trim();
            var isTableStart = line.StartsWith("|") && i + 1 < lines.Length
                && Regex.IsMatch(lines[i + 1].Trim(), "^\\|[\\s:|-]+\\|$");
            if (!isTableStart)
            {
                tableLines.Add(lines[i]);
                i++;
                continue;
            }

            var alignments = GetTableAlignments(lines[i + 1].Trim());
            var tableHtml = "<table class=\"md-table\">\n<thead>\n<tr>"
                + GetTableCells(line, "th", alignments)
                + "</tr>\n</thead>\n<tbody>";
            i += 2;
            while (i < lines.Length && lines[i].Trim().StartsWith("|"))
            {
                tableHtml += "\n<tr>" + GetTableCells(lines[i].Trim(), "td", alignments) + "</tr>";
                i++;
            }
            tableLines.Add(tableHtml + "\n</tbody>\n</table>");
        }
        return string.Join("\n", tableLines);
    }

    private static string GetTableCells(string row, string cellTag, List<string> alignments)
    {
        var cellsHtml = new StringBuilder();
        var cells = GetTableRowCells(row);
        for (var i = 0; i < cells.Count; i++)
        {
            var style = i < alignments.Count && alignments[i].Length > 0
                ? $" style=\"text-align:{alignments[i]}\""
                : "";
            cellsHtml.Append($"<{cellTag}{style}>{cells[i].Trim()}</{cellTag}>");
        }
        return cellsHtml.ToString();
    }

    private static List<string> GetTableRowCells(string row) =>
        row.Trim().Trim('|').Split('|').ToList();

    private static List<string> GetTableAlignments(string separatorRow) =>
        GetTableRowCells(separatorRow).Select(cell =>
        {
            cell = cell.Trim();
            var left = cell.StartsWith(':');
            var right = cell.EndsWith(':');
            if (left && right) return "center";
            if (right) return "right";
            if (left) return "left";
            return "";
        }).ToList();

    private static string GetPTags(string html)
    {
        html = Regex.Replace(html, "\\n\\n+", "\n\n");
        var paragraphs = html.Split("\n\n")
            .Where(paragraph => !string.IsNullOrWhiteSpace(paragraph))
            .Select(paragraph => paragraph.Trim());
        return string.Join("\n", paragraphs.Select(paragraph =>
        {
            if (BlockTagPrefixes.Any(prefix => paragraph.StartsWith(prefix)))
                return paragraph;
            if (paragraph.Contains("<table") || paragraph.Contains("<pre><code"))
                return paragraph;
            return "<p>" + paragraph.Replace("\n", "<br>") + "</p>";
        }));
    }
}
