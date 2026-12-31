// This file is part of the Genova project licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for more information.

using AngleSharp.Dom;
using Genova.Common.Execution;
using Genova.Common.Html;
using Genova.Common.Websites;

namespace Genova.ExamineRoomCom.Html;

/// <summary>
/// Keeps selected phrases together in paragraphs, list items and headings.
/// </summary>
internal sealed class NoWrapModifier : IHtmlModifier
{
    private static readonly string[] Phrases = ["TRS-80", "MS-DOS"];

    /// <inheritdoc/>
    public void Initialize(IExecutionContext executionContext, IWebsite website)
    {
        // No initialization required.
    }

    /// <inheritdoc/>
    public void Modify(IDocument document)
    {
        foreach (IElement main in document.QuerySelectorAll("body > main"))
        {
            foreach (string phrase in Phrases)
            {
                // Snapshot matches before editing the tree, including text inside inline markup.
                var matches = main.Descendants<IText>()
                    .Where(text => text.Data.Contains(phrase, StringComparison.Ordinal))
                    .ToArray();

                foreach (IText text in matches)
                {
                    IElement? parent = text.ParentElement;
                    if (parent?.Closest("p, li, h1, h2, h3, h4, h5, h6") is null ||
                        parent.Closest(".nowrap, script, style, textarea") is not null)
                    {
                        continue;
                    }

                    string[] parts = text.Data.Split(phrase, StringSplitOptions.None);
                    List<INode> nodes = [document.CreateTextNode(parts[0])];
                    foreach (string part in parts.Skip(1))
                    {
                        IElement span = document.CreateElement("span");
                        span.ClassName = "nowrap";
                        span.TextContent = phrase;
                        nodes.Add(span);
                        nodes.Add(document.CreateTextNode(part));
                    }

                    text.Replace(nodes.ToArray());
                }
            }
        }
    }
}
