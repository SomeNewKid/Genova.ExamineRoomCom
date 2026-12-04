// This file is part of the Genova project licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for more information.

using System.Text;
using AngleSharp.Dom;
using Genova.Common.Execution;
using Genova.Common.Html;
using Genova.Common.Websites;
using Genova.ExamineRoomCom.Models;
using Genova.ExamineRoomCom.Utilities;

namespace Genova.ExamineRoomCom.Html;

/// <summary>
/// A modifier for the home page game timeline.
/// </summary>
internal sealed class GameTimelineModifier : IHtmlModifier
{
    private string? _path;

    /// <inheritdoc/>
    public void Initialize(IExecutionContext executionContext, IWebsite website)
    {
        string pathAndQuery = executionContext.RequestContext.PathAndQuery;
        _path = pathAndQuery.Split('?')[0];
    }

    /// <inheritdoc/>
    public void Modify(IDocument document)
    {
        foreach (IElement p in document.QuerySelectorAll("p"))
        {
            string text = p.TextContent.Trim();

            if (IsTimelinePlaceholder(text))
            {
                // Build the replacement HTML.
                string timelineHtml = GetTimelineHtml();

                // Parse the HTML and replace the placeholder <p> element
                IElement tempDoc = document.CreateElement("div");
                tempDoc.InnerHtml = timelineHtml;
                IElement? timelineElement = tempDoc.FirstElementChild;
                if (timelineElement != null)
                {
                    p.Replace(timelineElement);
                }

                break;
            }
        }
    }

    private static string GetTimelineHtml()
    {
        Game[] games = GameHelper.GetGames();
        StringBuilder html = new StringBuilder();
        html.AppendLine("<div>");
        foreach (Game game in games)
        {
            html.Append("<p>");
            html.Append($"<a href=\"/{game.Slug}\">");
            html.Append(game.Title);
            html.Append("</a>");
            html.AppendLine("</p>");
        }

        html.AppendLine("</div>");
        return html.ToString();
    }

    private static bool IsTimelinePlaceholder(string text)
    {
        return text.StartsWith(":::", StringComparison.Ordinal) &&
               text.Contains("TIMELINE", StringComparison.OrdinalIgnoreCase) &&
               text.EndsWith(":::", StringComparison.Ordinal);
    }
}
