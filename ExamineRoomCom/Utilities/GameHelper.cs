// This file is part of the Genova project licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for more information.

using System.Text.Json;
using Genova.Common.Utilities;
using Genova.ExamineRoomCom.Models;

namespace Genova.ExamineRoomCom.Utilities;

/// <summary>
/// Provides utility methods for the games presented by the website.
/// </summary>
internal static class GameHelper
{
    /// <summary>
    /// Gets the games presented by the website.
    /// </summary>
    /// <returns>An array of <see cref="Game"/> objects.</returns>
    internal static Game[] GetGames()
    {
        string filePath = "Data/games.json";

        string? content = null;
        Stream? stream = FileHelper.GetEmbeddedResourceStream(typeof(Website), filePath);
        if (stream != null)
        {
            using (StreamReader reader = new(stream))
            {
                content = reader.ReadToEnd();
            }
        }

        if (content != null)
        {
            JsonSerializerOptions options = new()
            {
                PropertyNameCaseInsensitive = true,
            };

            return JsonSerializer.Deserialize<Game[]>(content, options) ?? Array.Empty<Game>();
        }

        return Array.Empty<Game>();
    }
}
