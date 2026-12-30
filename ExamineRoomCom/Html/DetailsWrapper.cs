// This file is part of the Genova project licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for more information.

using AngleSharp.Dom;
using Genova.Common.Execution;
using Genova.Common.Html;
using Genova.Common.Websites;

namespace Genova.ExamineRoomCom.Html;

/// <summary>
/// Converts GAME, TIPS and SPOILERS blocks into collapsible details with the first paragraph as the summary.
/// </summary>
internal sealed class DetailsWrapper : IHtmlModifier
{
    /// <inheritdoc/>
    public void Initialize(IExecutionContext executionContext, IWebsite website)
    {
        // No initialization required.
    }

    /// <inheritdoc/>
    public void Modify(IDocument document)
    {
        foreach (IElement start in document.QuerySelectorAll("p"))
        {
            string? closingMarker = GetMarker(start) switch
            {
                "::: GAME :::" => "::: /GAME :::",
                "::: TIPS :::" => "::: /TIPS :::",
                "::: SPOILERS :::" => "::: /SPOILERS :::",
                _ => null,
            };
            if (closingMarker is null)
            {
                continue;
            }

            // Validate the sibling range before moving any content.
            IElement? title = null;
            IElement? end = start.NextElementSibling;
            while (end is not null && GetMarker(end) is null)
            {
                if (end.LocalName == "p")
                {
                    title ??= end;
                }

                end = end.NextElementSibling;
            }

            if (title is null || end is null || GetMarker(end) != closingMarker)
            {
                continue;
            }

            IElement details = document.CreateElement("details");
            if (closingMarker == "::: /SPOILERS :::")
            {
                details.ClassName = "spoilers";
            }

            IElement summary = document.CreateElement("summary");
            details.AppendChild(summary);
            while (title.FirstChild is INode child)
            {
                summary.AppendChild(child);
            }

            title.Remove();
            while (start.NextSibling is INode node && node != end)
            {
                details.AppendChild(node);
            }

            start.Replace(details);
            end.Remove();
        }
    }

    private static string? GetMarker(IElement element)
    {
        if (element.LocalName != "p")
        {
            return null;
        }

        string text = element.TextContent.Trim();
        if (!text.StartsWith(":::", StringComparison.Ordinal))
        {
            return null;
        }

        string marker = text.ToUpperInvariant();
        return marker is "::: GAME :::" or "::: /GAME :::"
            or "::: TIPS :::" or "::: /TIPS :::"
            or "::: SPOILERS :::" or "::: /SPOILERS :::"
            ? marker
            : null;
    }
}
