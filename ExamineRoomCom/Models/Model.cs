// This file is part of the Genova project licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for more information.

using Genova.Common.Attributes;

namespace Genova.ExamineRoomCom.Models;

/// <summary>
/// This class represents a model in the NibblonNet website.
/// </summary>
 // <notes>
 // 1. The purpose of this class is to have any View in the NibblonNet project use this internal model,
 //    which "ties" the view to this project and disallows other websites using the view.
 // </notes>
[CodeQuality(Unsealed = true, Justification = "Intended as base class for all models.")]
internal class Model
{
    /// <summary>
    /// Gets or sets the essential CSS for webpages.
    /// </summary>
    public string EssentialCss { get; set; } = string.Empty;
}
