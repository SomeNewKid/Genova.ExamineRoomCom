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
    private string[] _queries = [];

    /// <inheritdoc/>
    public void Initialize(IExecutionContext executionContext, IWebsite website)
    {
        string pathAndQuery = executionContext.RequestContext.PathAndQuery;
        string[] pathQuery = pathAndQuery.Split('?', 2);
        string path = pathQuery[0];
        if (pathQuery.Length > 1)
        {
            _queries = pathQuery[1].Split('&', StringSplitOptions.RemoveEmptyEntries);
        }

        if (path.StartsWith('/'))
        {
            _path = path;
        }
        else
        {
            _path = "/" + path;
        }
    }

    /// <inheritdoc/>
    public void Modify(IDocument document)
    {
        if (string.IsNullOrEmpty(_path) ||
            !_path.Equals("/", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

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

                if (!_queries.Contains("essential"))
                {
                    AddTimelineStylesheet(document);
                }

                break;
            }
        }
    }

    private static string GetTimelineHtml()
    {
        Game[] games = GameHelper.GetGames();

        Dictionary<int, List<Game>> groupedGames = GroupGamesByYear(games);

        List<int> years = groupedGames.Keys.ToList();
        years.Sort();


        StringBuilder html = new ();
        html.AppendLine("""
            <div class="timeline">
              <div class="timeline-key" aria-hidden="true">
                <span>Text adventure games</span>
                <span>Graphical adventure games</span>
              </div>
              <ol class="timeline-years" role="list">
            """);

        foreach (int year in years)
        {
            html.AppendLine($"""
                <li class="timeline-year">
                    <h2><span>{year}</span></h2>
                    <ul class="timeline-games" role="list">                
                """);

            List<Game> gamesInYear = groupedGames[year];
            foreach (Game game in gamesInYear)
            {
                html.Append("<li class=\"timeline-game ");
                html.Append(game.Kind.Equals("text", StringComparison.OrdinalIgnoreCase) ? "text-game" : "graphical-game");
                html.Append("\"><a href=\"/");
                html.Append(game.Slug);
                html.Append("\">");
                html.Append(game.Title);
                html.Append("</a>");
                html.AppendLine("</li>");
            }

            html.AppendLine("</ul></li>");
        }

        html.AppendLine("""            
              </ol>
            </div>
            """);
        return html.ToString();
    }

    private static Dictionary<int, List<Game>> GroupGamesByYear(Game[] games)
    {
        Dictionary<int, List<Game>> gamesByYear = [];
        foreach (Game game in games)
        {
            if (!gamesByYear.TryGetValue(game.Year, out List<Game>? value))
            {
                value = [];
                gamesByYear[game.Year] = value;
            }

            value.Add(game);
        }

        return gamesByYear;
    }

    private static bool IsTimelinePlaceholder(string text)
    {
        return text.StartsWith(":::", StringComparison.Ordinal) &&
               text.Contains("TIMELINE", StringComparison.OrdinalIgnoreCase) &&
               text.EndsWith(":::", StringComparison.Ordinal);
    }

    private static void AddTimelineStylesheet(IDocument document)
    {
        IElement? head = document.Head;
        if (head is null)
        {
            return;
        }

        IElement link = document.CreateElement("link");
        link.SetAttribute("rel", "stylesheet");
        link.SetAttribute("href", "/-/styles/timeline.css");
        head.AppendChild(link);
    }
}
