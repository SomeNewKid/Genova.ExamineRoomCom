// This file is part of the Genova project licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for more information.

using System.Globalization;
using AngleSharp.Dom;
using AngleSharp.Html.Dom;
using Genova.Common.Execution;
using Genova.Common.Html;
using Genova.Common.Websites;
using Genova.ExamineRoomCom.Models;
using Genova.ExamineRoomCom.Utilities;

namespace Genova.ExamineRoomCom.Html;

/// <summary>
/// Injects the game's release year into the title of the review.
/// </summary>
internal sealed class GameYearModifier : IHtmlModifier
{
    private string? _slug;

    /// <inheritdoc/>
    public void Initialize(IExecutionContext executionContext, IWebsite website)
    {
        // Extract the path (without query string) from PathAndQuery.
        string pathAndQuery = executionContext.RequestContext.PathAndQuery;
        string path = pathAndQuery.Split('?')[0];
        if (path.StartsWith('/'))
        {
            _slug = path.Substring(1);
        }
        else
        {
            _slug = path;
        }
    }

    /// <inheritdoc/>
    public void Modify(IDocument document)
    {
        if (string.IsNullOrEmpty(_slug))
        {
            return;
        }

        Game? game = GetGame(_slug);

        if (game is null)
        {
            return;
        }

        if (game.Year < 1900)
        {
            return;
        }

        AddYearToHeading(document, game);
    }

    private static Game? GetGame(string slug)
    {
        Game[] games = GameHelper.GetGames();

        foreach (Game game in games)
        {
            if (game.Slug.Equals(slug, StringComparison.Ordinal))
            {
                return game;
            }
        }

        return null;
    }

    private static void AddYearToHeading(IDocument document, Game game)
    {
        IElement? body = document.Body;
        if (body is null)
        {
            return;
        }

        IHtmlHeadingElement? heading = document.QuerySelector("h1") as IHtmlHeadingElement;
        if (heading is null)
        {
            return;
        }

        IElement span = document.CreateElement("span");
        span.ClassName = "release-year";
        span.SetAttribute("aria-label", $"released in {game.Year}");
        span.TextContent = game.Year.ToString(CultureInfo.InvariantCulture);
        heading.AppendChild(document.CreateTextNode(" "));
        heading.AppendChild(span);
    }
}
