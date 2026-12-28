// This file is part of the Genova project licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for more information.

using System.Globalization;
using AngleSharp.Dom;
using Genova.Common.Execution;
using Genova.Common.Html;
using Genova.Common.Websites;

namespace Genova.ExamineRoomCom.Html;

/// <summary>
/// Converts image URL fragments such as #1448x1086 into width and height attributes.
/// </summary>
internal sealed class ImageDimensionsModifier : IHtmlModifier
{
    /// <inheritdoc/>
    public void Initialize(IExecutionContext executionContext, IWebsite website)
    {
        // No initialization required.
    }

    /// <inheritdoc/>
    public void Modify(IDocument document)
    {
        foreach (IElement image in document.QuerySelectorAll("img[src]"))
        {
            string? src = image.GetAttribute("src");
            int fragment = src?.IndexOf('#') ?? -1;
            if (src is null || fragment <= 0)
            {
                continue;
            }

            string[] dimensions = src[(fragment + 1)..].Split('x');
            if (dimensions.Length != 2 || !IsDimension(dimensions[0]) || !IsDimension(dimensions[1]))
            {
                continue;
            }

            image.SetAttribute("src", src[..fragment]);
            image.SetAttribute("width", dimensions[0]);
            image.SetAttribute("height", dimensions[1]);
        }
    }

    private static bool IsDimension(string value)
    {
        return int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out int dimension)
            && dimension > 0;
    }
}
