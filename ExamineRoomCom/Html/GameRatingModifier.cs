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
using static System.Net.Mime.MediaTypeNames;

namespace Genova.ExamineRoomCom.Html;

/// <summary>
/// Injects the game's ratings into the review.
/// </summary>
internal sealed class GameRatingModifier : IHtmlModifier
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

        if (game.Actual < 0.0f || game.Actual > 5.0f)
        {
            return;
        }

        ReplaceScorePlaceholders(document, game);
        AppendScorecard(document, game);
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

    // For example:
    //    So I'm giving Zork {{actual_rating}} out of 5 stars.
    //    So I'm rating Zork a {{actual_rating}}-star, {{expected_rating}}-star adventure game.
    private static void ReplaceScorePlaceholders(IDocument document, Game game)
    {
        IElement? body = document.Body;
        if (body is null)
        {
            return;
        }

        string actualScore = PresentScore(game.Actual);
        string expectationScore = PresentScore(game.Expected);

        foreach (IElement p in document.QuerySelectorAll("p"))
        {
            IHtmlParagraphElement? paragraph = p as IHtmlParagraphElement;
            if (paragraph is not null)
            {
                ReplaceScorePlaceholders(paragraph, actualScore, expectationScore);
            }
        }
    }

    private static void ReplaceScorePlaceholders(
        IHtmlParagraphElement paragraph,
        string actualScore,
        string expectationScore)
    {
        bool changed = false;
        string text = paragraph.TextContent;
        if (text.Contains("{{actual_rating}}", StringComparison.Ordinal))
        {
            text = text.Replace("{{actual_rating}}", actualScore, StringComparison.Ordinal);
            changed = true;
        }

        if (text.Contains("{{expected_rating}}", StringComparison.Ordinal))
        {
            text = text.Replace("{{expected_rating}}", expectationScore, StringComparison.Ordinal);
            changed = true;
        }

        if (text.Contains("{{expectation_rating}}", StringComparison.Ordinal))
        {
            text = text.Replace("{{expectation_rating}}", expectationScore, StringComparison.Ordinal);
            changed = true;
        }

        if (changed)
        {
            paragraph.TextContent = text;
        }
    }

    private static void AppendScorecard(IDocument document, Game game)
    {
        IElement? body = document.Body;
        if (body is null)
        {
            return;
        }

        IElement wrapper = document.CreateElement("div");
        wrapper.ClassName = "game-scorecard reading-area";

        IElement heading = document.CreateElement("h2");
        heading.TextContent = "Al's Ratings";
        wrapper.AppendChild(heading);

        IElement definitionList = document.CreateElement("dl");
        definitionList.ClassName = "game-ratings";

        string actualScore = PresentScore(game.Actual);
        string expectedScore = PresentScore(game.Expected);

        AppendRatingRow(document, definitionList, "Actual rating", actualScore);
        AppendRatingRow(document, definitionList, "Expected rating", expectedScore);

        wrapper.AppendChild(definitionList);

        IElement footnote = document.CreateElement("p");
        footnote.ClassName = "game-ratings-footnote";
        IElement reference = document.CreateElement("a");
        reference.SetAttribute("href", "/notices#rating-system");
        reference.TextContent = "about the rating system";
        footnote.TextContent = "Learn ";
        footnote.AppendChild(reference);
        footnote.AppendChild(document.CreateTextNode("."));
        wrapper.AppendChild(footnote);

        // Insert after <main> as a sibling.
        IElement? main = document.QuerySelector("main");
        if (main?.Parent is null)
        {
            return;
        }

        INode? nextSibling = main.NextSibling;
        if (nextSibling is null)
        {
            main.Parent.AppendChild(wrapper);
        }
        else
        {
            main.Parent.InsertBefore(wrapper, nextSibling);
        }
    }

    private static void AppendRatingRow(
        IDocument document,
        IElement definitionList,
        string termText,
        string score)
    {
        IElement term = document.CreateElement("dt");
        term.TextContent = termText;

        IElement description = document.CreateElement("dd");

        IElement starRating = document.CreateElement("span");
        starRating.ClassName = "star-rating";
        starRating.SetAttribute("data-rating", score);

        IElement starRatingText = document.CreateElement("span");
        starRatingText.ClassName = "star-rating-text";
        starRatingText.TextContent = $"{score} out of 5 stars";

        IElement starRatingStars = document.CreateElement("span");
        starRatingStars.ClassName = "star-rating-stars";
        starRatingStars.SetAttribute("aria-hidden", "true");

        starRating.AppendChild(starRatingText);
        starRating.AppendChild(starRatingStars);
        description.AppendChild(starRating);

        definitionList.AppendChild(term);
        definitionList.AppendChild(description);
    }

    // Examples:
    // 0.0 -> "0"
    // 0.5 -> "0.5"
    // 1.0 -> "1"
    // 1.5 -> "1.5"
    private static string PresentScore(float score)
    {
        string presentation = score.ToString("0.0", CultureInfo.InvariantCulture);
        if (presentation.EndsWith(".0", StringComparison.Ordinal))
        {
            presentation = presentation.Substring(0, presentation.Length - 2);
        }

        return presentation;
    }
}
