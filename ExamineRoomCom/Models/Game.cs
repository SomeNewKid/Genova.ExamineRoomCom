// This file is part of the Genova project licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for more information.

namespace Genova.ExamineRoomCom.Models;

/// <summary>
/// Represents a game reviewed on this website.
/// </summary>
internal class Game
{
    /// <summary>
    /// Gets or sets the URL slug of the game.
    /// </summary>
    public string Slug { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the title of the game.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the year the game was released.
    /// </summary>
    public int Year { get; set; }
}
