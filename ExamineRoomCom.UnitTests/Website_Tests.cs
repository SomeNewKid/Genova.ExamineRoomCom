// This file is part of the Genova project licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for more information.

using Microsoft.Extensions.Configuration;

namespace Genova.ExamineRoomCom.UnitTests;

public class Website_Tests
{
    [Fact]
    public void Website_name()
    {
        // Arrange
        string appsettings = """
            {
                "Websites": [
                    {
                        "WebsiteId": "f4f0e2f9-5e7d-4c7e-91a9-6b4c8f2d13ab",
                        "Name": "Examine Room"
                    }
                ]
            }
            """;

        IConfigurationRoot configuration = new ConfigurationBuilder()
            .AddJsonStream(new MemoryStream(System.Text.Encoding.UTF8.GetBytes(appsettings)))
            .Build();

        // Act
        Website website = new(configuration);

        // Assert
        Assert.Equal("Examine Room", website.Name);
    }
}
