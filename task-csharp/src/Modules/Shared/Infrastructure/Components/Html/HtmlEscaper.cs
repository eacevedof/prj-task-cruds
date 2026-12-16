using System.Text;

namespace TaskCSharp.Modules.Shared.Infrastructure.Components.Html;

public sealed class HtmlEscaper
{
    public static HtmlEscaper GetInstance() => new();

    public string GetEscapedHtml(string text)
    {
        var escaped = new StringBuilder(text.Length);
        foreach (var character in text)
        {
            switch (character)
            {
                case '&': escaped.Append("&amp;"); break;
                case '<': escaped.Append("&lt;"); break;
                case '>': escaped.Append("&gt;"); break;
                case '"': escaped.Append("&quot;"); break;
                case '\'': escaped.Append("&#039;"); break;
                default: escaped.Append(character); break;
            }
        }
        return escaped.ToString();
    }
}
