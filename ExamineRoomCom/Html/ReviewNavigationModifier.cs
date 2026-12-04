// This file is part of the Genova project licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for more information.

using System.Collections;
using System.Collections.Specialized;
using AngleSharp.Dom;
using Genova.Common.Execution;
using Genova.Common.Html;
using Genova.Common.Markdown;
using Genova.Common.Utilities;
using Genova.Common.Websites;
using Genova.ExamineRoomCom.Models;
using Genova.ExamineRoomCom.Utilities;

namespace Genova.ExamineRoomCom.Html;

/// <summary>
/// Injects "Previous review" and "Next review" hyperlinks after the &lt;main&gt; element on review pages.
/// </summary>
internal sealed class ReviewNavigationModifier : IHtmlModifier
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

        ReviewLinkPair pair = FindPreviousAndNextReview(_slug);
        if (pair.Previous is null && pair.Next is null)
        {
            return;
        }

        BuildReviewNavigation(document, pair.Previous, pair.Next);
        AddBodyClass(document);
    }

    private static void AddBodyClass(IDocument document)
    {
        document.Body!.ClassList.Add("has-review-navigation");
    }

    private static ReviewLinkPair FindPreviousAndNextReview(string currentReviewSlug)
    {
        Game[] games = GameHelper.GetGames();

        KeyValuePair<string, string>? previous = null;
        KeyValuePair<string, string>? current = null;
        KeyValuePair<string, string>? next = null;

        foreach (Game game in games)
        {
            if (game.Slug.Equals(currentReviewSlug, StringComparison.Ordinal))
            {
                current = new KeyValuePair<string, string>($"/{game.Slug}", game.Title);
            }
            else if (current != null)
            {
                next = new KeyValuePair<string, string>($"/{game.Slug}", game.Title);
                break;
            }
            else
            {
                previous = new KeyValuePair<string, string>($"/{game.Slug}", game.Title);
            }
        }

        if (current is null)
        {
            // Current page is not a game review.
            return new ReviewLinkPair(null, null);
        }

        return new ReviewLinkPair(previous, next);
    }

    // <div class="review-navigation-links">
    //   <nav aria-label="Review navigation" class="layout-container">
    //     <div class="review-nav">
    //       <div class="previous-review review-card">...</div>
    //       <div class="next-review review-card">...</div>
    //     </div>
    //   </nav>
    // </div>
    private static void BuildReviewNavigation(
        IDocument document,
        KeyValuePair<string, string>? previous,
        KeyValuePair<string, string>? next)
    {
        IElement wrapper = document.CreateElement("div");
        wrapper.ClassList.Add("review-navigation-links");

        IElement nav = document.CreateElement("nav");
        nav.SetAttribute("aria-label", "Review navigation");
        nav.ClassList.Add("layout-container");

        IElement reviewNav = document.CreateElement("div");
        reviewNav.ClassList.Add("review-nav");

        IElement previousCard = BuildReviewCard(
            document,
            "previous-review",
            "review-card",
            previous,
            directionLabel: "Previous",
            linkClass: "prev-review");

        IElement nextCard = BuildReviewCard(
            document,
            "next-review",
            "review-card",
            next,
            directionLabel: "Next",
            linkClass: "next-review");

        reviewNav.AppendChild(previousCard);
        reviewNav.AppendChild(nextCard);

        nav.AppendChild(reviewNav);
        wrapper.AppendChild(nav);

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

    private static IElement BuildReviewCard(
        IDocument document,
        string positionClass,
        string cardClass,
        KeyValuePair<string, string>? review,
        string directionLabel,
        string linkClass)
    {
        IElement card = document.CreateElement("div");
        card.ClassList.Add(positionClass);
        card.ClassList.Add(cardClass);

        if (review is null)
        {
            // Use &nbsp; placeholder to preserve layout.
            card.InnerHtml = "&nbsp;";
            return card;
        }

        IElement link = BuildReviewLink(
            document,
            review.Value.Key,
            review.Value.Value,
            directionLabel,
            linkClass);

        card.AppendChild(link);
        return card;
    }

    private static IElement BuildReviewLink(
        IDocument document,
        string href,
        string title,
        string directionLabel,
        string linkClass)
    {
        IElement a = document.CreateElement("a");
        a.SetAttribute("href", href);
        a.ClassName = linkClass;

        string? imageName = GetHeroImageName(href);
        if (!string.IsNullOrEmpty(imageName))
        {
            IElement img = document.CreateElement("img");
            img.SetAttribute("src", $"/-/images/thumbnails/{imageName}.jpg");
            img.SetAttribute("width", "311");
            img.SetAttribute("height", "156");
            img.SetAttribute("alt", "");
            img.SetAttribute("role", "presentation");
            a.AppendChild(img);
        }

        IElement label = document.CreateElement("span");
        label.TextContent = $"{directionLabel}:";
        a.AppendChild(label);

        // Text node for the review title (no extra span)
        a.AppendChild(document.CreateTextNode($" {title}"));

        return a;
    }

    private static string? GetHeroImageName(string path)
    {
        string normalized = NormalizePath(path);

        string? markdown = PageRenderer.GetMarkdown(normalized);
        if (string.IsNullOrWhiteSpace(markdown))
        {
            return null;
        }

        MarkdownDocument? doc = MarkdownDocument.Parse(markdown);
        if (doc is null)
        {
            return null;
        }

        return doc.Metadata.TryGetValue("image", out string? value) ? value : null;
    }

    private static string NormalizePath(string? path)
    {
        if (string.IsNullOrEmpty(path))
        {
            return "/";
        }

        string p = path.Split('?')[0];
        p = p.StartsWith('/') ? p : "/" + p;

        if (p.Length > 1 && p.EndsWith('/'))
        {
            p = p.TrimEnd('/');
        }

        return p;
    }

    private readonly struct ReviewLinkPair
    {
        public ReviewLinkPair(KeyValuePair<string, string>? previous, KeyValuePair<string, string>? next)
        {
            Previous = previous;
            Next = next;
        }

        public KeyValuePair<string, string>? Previous { get; }

        public KeyValuePair<string, string>? Next { get; }
    }
}
