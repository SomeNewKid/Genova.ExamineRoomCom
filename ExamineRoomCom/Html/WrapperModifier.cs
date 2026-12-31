// This file is part of the Genova project licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for more information.

using AngleSharp.Dom;
using Genova.Common.Execution;
using Genova.Common.Html;
using Genova.Common.Websites;
using Genova.ExamineRoomCom.Utilities;

namespace Genova.ExamineRoomCom.Html;

/// <summary>
/// A modifier that wraps content between WRAPPER instructions in a div, applying any attributes.
/// </summary>
internal sealed class WrapperModifier : IHtmlModifier
{
    /// <inheritdoc/>
    public void Initialize(IExecutionContext executionContext, IWebsite website)
    {
        // No initialization required.
    }

    /// <inheritdoc/>
    public void Modify(IDocument document)
    {
        // Process wrapper blocks repeatedly until no more are found.
        while (true)
        {
            var paragraphs = document.QuerySelectorAll("p").ToList();

            // Find the next start instruction
            int startIdx = -1;
            Dictionary<string, string> attributes = new();
            for (int i = 0; i < paragraphs.Count; i++)
            {
                string text = paragraphs[i].TextContent.Trim();
                if (IsWrapperStart(text))
                {
                    startIdx = i;
                    attributes = InstructionHelper.ParseAttributes(text);
                    break;
                }
            }

            // No more start markers found -> we're done
            if (startIdx == -1)
            {
                break;
            }

            // Find the corresponding end instruction after the start
            int endIdx = -1;
            for (int j = startIdx + 1; j < paragraphs.Count; j++)
            {
                string text = paragraphs[j].TextContent.Trim();
                if (IsWrapperEnd(text))
                {
                    endIdx = j;
                    break;
                }
            }

            // If we didn't find a matching end, stop processing to avoid partial/inconsistent changes
            if (endIdx == -1 || endIdx <= startIdx)
            {
                break;
            }

            // Collect paragraphs to wrap (they will be reparented)
            List<IElement> toWrap = paragraphs.GetRange(startIdx + 1, endIdx - startIdx - 1);

            // Create the wrapper <div> and apply attributes
            IElement div = document.CreateElement("div");
            foreach (KeyValuePair<string, string> kvp in attributes)
            {
                div.SetAttribute(kvp.Key, kvp.Value);
            }

            // Move the selected paragraphs into the div
            foreach (IElement p in toWrap)
            {
                div.AppendChild(p);
            }

            // Insert the <div> at the position of the wrapped content (before the end instruction paragraph)
            IElement? parent = paragraphs[startIdx].ParentElement;
            parent?.InsertBefore(div, paragraphs[endIdx]);

            // Remove the start and end instruction paragraphs
            paragraphs[startIdx].Remove();
            paragraphs[endIdx].Remove();

            // Loop again to find and process the next WRAPPER ... /WRAPPER block
        }
    }

    private static bool IsWrapperStart(string text)
    {
        return text.StartsWith(":::", StringComparison.Ordinal) &&
               text.Contains(" WRAPPER ", StringComparison.OrdinalIgnoreCase) &&
               text.EndsWith(":::", StringComparison.Ordinal);
    }

    private static bool IsWrapperEnd(string text)
    {
        return text.StartsWith(":::", StringComparison.Ordinal) &&
               text.Contains(" /WRAPPER ", StringComparison.OrdinalIgnoreCase) &&
               text.EndsWith(":::", StringComparison.Ordinal);
    }
}
