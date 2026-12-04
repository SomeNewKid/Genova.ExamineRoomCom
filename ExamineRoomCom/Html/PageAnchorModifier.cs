// This file is part of the Genova project licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for more information.

using AngleSharp.Dom;
using Genova.Common.Execution;
using Genova.Common.Html;
using Genova.Common.Websites;

namespace Genova.ExamineRoomCom.Html;

/// <summary>
/// Adds an anchor identifier tag to specific elements.
/// </summary>
internal sealed class PageAnchorModifier : IHtmlModifier
{
    private string? _path;

    /// <inheritdoc/>
    public void Initialize(IExecutionContext executionContext, IWebsite website)
    {
        // Extract the path (without query string) from PathAndQuery.
        string pathAndQuery = executionContext.RequestContext.PathAndQuery;
        string path = pathAndQuery.Split('?')[0];
        if (string.IsNullOrEmpty(path))
        {
            _path = "/";
        }
        else
        {
            _path = path;
        }
    }

    /// <inheritdoc/>
    public void Modify(IDocument document)
    {
        if (string.IsNullOrEmpty(_path))
        {
            return;
        }

        if (!_path.Equals("/notices", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        foreach (IElement h2 in document.QuerySelectorAll("h2"))
        {
            string text = h2.TextContent.Trim();

            if (!text.Equals("Rating system", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            h2.SetAttribute("id", "rating-system");
            break;
        }
    }
}
