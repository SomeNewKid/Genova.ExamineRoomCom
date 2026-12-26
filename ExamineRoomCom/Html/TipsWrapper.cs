// This file is part of the Genova project licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for more information.

using AngleSharp.Dom;
using Genova.Common.Execution;
using Genova.Common.Html;
using Genova.Common.Websites;

namespace Genova.ExamineRoomCom.Html;

/// <summary>
/// Converts TIPS blocks into collapsible details with the first paragraph as the summary.
/// </summary>
internal sealed class TipsWrapper : IHtmlModifier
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
            if (!IsMarker(start, "::: TIPS :::"))
            {
                continue;
            }

            // Validate the sibling range before moving any content.
            IElement? title = null;
            IElement? end = start.NextElementSibling;
            while (end is not null && !IsMarker(end, "::: /TIPS :::"))
            {
                if (IsMarker(end, "::: TIPS :::"))
                {
                    break;
                }

                if (end.LocalName == "p")
                {
                    title ??= end;
                }

                end = end.NextElementSibling;
            }

            if (title is null || end is null || !IsMarker(end, "::: /TIPS :::"))
            {
                continue;
            }

            IElement details = document.CreateElement("details");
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

    private static bool IsMarker(IElement element, string marker)
    {
        return element.LocalName == "p" &&
            element.TextContent.Trim().Equals(marker, StringComparison.OrdinalIgnoreCase);
    }
}
