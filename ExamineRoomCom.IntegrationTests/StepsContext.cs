// This file is part of the Genova project licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for more information.

using Reqnroll;

namespace Genova.ExamineRoomCom.IntegrationTests;

[Binding]
public class StepsContext : Testing.IntegrationTests.StepsContext<Host.Program>
{
    private const string AppSettings = """
            {
                "Logging": {
                    "LogLevel": {
                        "Default": "Information",
                        "Microsoft.AspNetCore": "Warning",
                        "Microsoft.AspNetCore.Mvc.Razor": "Debug",
                        "Microsoft.ReverseProxy.Matching": "Debug",
                        "Microsoft.Hosting.Lifetime": "Information"
                    }
                },
                "AllowedHosts": "*",
                "Websites": [
                    {
                        "Name": "examine-room-com",
                        "WebsiteId": "f4f0e2f9-5e7d-4c7e-91a9-6b4c8f2d13ab",
                        "TenantId": "a1c9b37e-8d24-4f6b-b0e3-7f9a52d4ce10",
                        "Hosts": [
                            "www.examineroom.com"
                        ],
                        "Settings": {
                            "Setting1": "Value7.1",
                            "Setting2": "Value7.2"
                        },
                        "Localization": {
                            "DefaultCulture": "en"
                        }
                    }
                ]
            }        
            """;

    public StepsContext() : base(AppSettings)
    {
    }
}
