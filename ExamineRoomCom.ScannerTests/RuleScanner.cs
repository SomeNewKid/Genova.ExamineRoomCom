// This file is part of the Genova project licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for more information.

using System.Text;
using Genova.Crawler;
using Genova.Scanner;
using Genova.Testing.ScannerTests;
using Microsoft.Extensions.Configuration;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Genova.ExamineRoomCom.ScannerTests;

[TestClass]
public class RuleScanner : RuleScanner_Base<Host.Program>
{
    readonly Website _website;

    public RuleScanner()
    {
        using MemoryStream stream = new(Encoding.UTF8.GetBytes(AppSettings));
        IConfiguration configuration = new ConfigurationBuilder().AddJsonStream(stream).Build();
        _website = new(configuration);
    }

    protected override string AppSettings
    {
        get
        {
            return """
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
                                "localhost:7287",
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
        }
    }

    protected override string Host
    {
        get
        {
            return "https://www.examineroom.com";
        }
    }

    protected override CrawlOptions CrawlOptions
    {
        get
        {
            return new CrawlOptions
            {
                PauseBetweenRequests = 100,
                StartingPaths = ["/hello/scanner"],
            };
        }
    }

    protected override ScanOptions ScanOptions
    {
        get
        {
            return new()
            {
                CorsPolicy = _website.GetCorsPolicy(),
                Thoroughness = 0.5m,
            };
        }
    }
}
