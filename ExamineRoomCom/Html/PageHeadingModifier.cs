// This file is part of the Genova project licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for more information.

using AngleSharp.Dom;
using Genova.Common.Execution;
using Genova.Common.Html;
using Genova.Common.Websites;

namespace Genova.ExamineRoomCom.Html;

/// <summary>
/// A modifier that moves the page heading to the top of the page layout container.
/// </summary>
internal sealed class PageHeadingModifier : IHtmlModifier
{
    /// <inheritdoc/>
    public void Initialize(IExecutionContext executionContext, IWebsite website)
    {
        // No initialization required for this modifier.
    }

    /// <inheritdoc/>
    public void Modify(IDocument document)
    {
        IElement? content = document.QuerySelector("main > article")
            ?? document.QuerySelector("main > div.content");
        if (content is null)
        {
            return;
        }

        IElement? layoutContainer = content.QuerySelector("div.layout-container");
        if (layoutContainer is null)
        {
            return;
        }

        IElement? heading = layoutContainer.QuerySelector("h1");
        if (heading is null)
        {
            return;
        }

        layoutContainer.InsertBefore(heading, layoutContainer.FirstChild);
    }
}
