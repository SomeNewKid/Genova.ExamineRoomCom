// This file is part of the Genova project licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for more information.

using System.Collections.Specialized;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using Genova.Common.Execution;
using Genova.Common.Utilities;
using Genova.Common.Websites;
using Genova.ExamineRoomCom.Utilities;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Genova.ExamineRoomCom.Endpoints;

/// <summary>
/// Provides methods for mapping sitemap endpoints.
/// </summary>
/// <remarks>
/// For more information, see https://www.sitemaps.org/protocol.html.
/// </remarks>
[SuppressMessage(
    "Major Code Smell",
    "S3267:Loops should be simplified with \"LINQ\" expressions",
    Justification = "Using a loop for better readability and maintainability.")]
internal static class SitemapPage
{
    private const string ErrorPath = "/error";

    private enum LinkExtractionMode
    {
        None,
        Headings,
        List,
    }

    /// <summary>
    /// Maps the sitemap endpoints to the specified endpoint route builder.
    /// </summary>
    /// <param name="endpoints">The <see cref="IEndpointRouteBuilder"/> to which to add the sitemap endpoints.</param>
    public static void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        MapSitemapXmlEndpoint(endpoints);
        MapSitemapHtmlEndpoint(endpoints);
    }

    private static void MapSitemapXmlEndpoint(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/sitemap.xml", (HttpContext httpContext) =>
        {
            string domain = httpContext.Request.Host.ToString();

            List<PrimaryPage> pages = GetPages();

            List<string> locs = [];
            locs.Add(SitemapLoc(domain, "/"));
            locs.Add(SitemapLoc(domain, "/sitemap"));

            foreach (PrimaryPage page in pages)
            {
                if (!page.Path.StartsWith(ErrorPath, StringComparison.OrdinalIgnoreCase))
                {
                    locs.Add(SitemapLoc(domain, page.Path));

                    foreach (object key in page.SecondaryPages.Keys)
                    {
                        string? secondaryPath = key as string;
                        if (!string.IsNullOrWhiteSpace(secondaryPath))
                        {
                            locs.Add(SitemapLoc(domain, secondaryPath));
                        }
                    }
                }
            }

            string set = string.Join("\n", locs);

            string xml = $"""
                <urlset xmlns="http://www.sitemaps.org/schemas/sitemap/0.9">
                {set}
                </urlset>
                """;

            return Results.Text(xml, "application/xml");
        })
        .WithMetadata(new WebsiteRouteInfo(Website.Identifier));
    }

    private static void MapSitemapHtmlEndpoint(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/sitemap", (HttpContext httpContext, IExecutionContextAccessor executionContextAccessor) =>
        {
            IExecutionContext executionContext = executionContextAccessor.Current;

            string query = StringHelper.GetNonNullValue(httpContext.Request.QueryString.Value);

            List<PrimaryPage> pages = GetPages();

            StringBuilder builder = new();
            builder.AppendLine("<h1>Sitemap</h1>");
            builder.AppendLine($"<p class=\"slim\"><a href=\"/\">Home</a></p>");

            AppendPrimaryPagesHtml(builder, pages);

            string fragment = builder.ToString();

            string? html = PageRenderer.RenderHtml(executionContext.RequestContext, fragment, query, null, "myst");

            return Results.Text(html, "text/html");
        })
        .WithMetadata(new WebsiteRouteInfo(Website.Identifier));
    }

    private static void AppendPrimaryPagesHtml(StringBuilder builder, List<PrimaryPage> pages)
    {
        foreach (PrimaryPage page in pages)
        {
            if (!page.Path.StartsWith(ErrorPath, StringComparison.OrdinalIgnoreCase))
            {
                builder.AppendLine($"<p><a href=\"{page.Path}\">{page.Title}</a></p>");
                if (page.SecondaryPages.Count > 0)
                {
                    builder.AppendLine("<ul>");
                    AppendSecondaryPagesHtml(builder, page.SecondaryPages);
                    builder.AppendLine("</ul>");
                }
            }
        }
    }

    private static void AppendSecondaryPagesHtml(StringBuilder builder, OrderedDictionary secondaryPages)
    {
        foreach (object key in secondaryPages.Keys)
        {
            string? secondaryPath = key as string;
            string? secondaryTitle = secondaryPages[key] as string;
            builder.AppendLine($"<li><a href=\"{secondaryPath}\">{secondaryTitle}</a></li>");
        }
    }

    private static string SitemapLoc(string domain, string path)
    {
        return $"""
                <url>
                    <loc>https://{domain}{path}</loc>
                </url>
                """;
    }

    private static List<PrimaryPage> GetPages()
    {
        List<PrimaryPage> pages = [];

        AddPages(pages, "/foundations");
        AddPages(pages, "/text-ai");
        AddPages(pages, "/vision-ai");
        AddPages(pages, "/audio-ai");
        AddPages(pages, "/multimodal-ai");
        AddPages(pages, "/agent-ai");
        AddPages(pages, "/other-ai");
        AddPages(pages, "/notices");

        return pages;
    }

    private static void AddPages(List<PrimaryPage> list, string path)
    {
        string? markdown = PageRenderer.GetMarkdown(path);
        if (!string.IsNullOrWhiteSpace(markdown))
        {
            string? title = MarkdownHelper.ExtractHeading(markdown);

            if (!string.IsNullOrWhiteSpace(title))
            {
                PrimaryPage page = new()
                {
                    Path = path,
                    Title = title,
                    Markdown = markdown,
                };

                LinkExtractionMode extractionMode = GetLinkExtractionMode(markdown);
                Dictionary<string, string> links = extractionMode switch
                {
                    LinkExtractionMode.Headings => MarkdownHelper.ExtractLinksFromHeadings(markdown),
                    LinkExtractionMode.List => MarkdownHelper.ExtractLinksFromList(markdown),
                    _ => [],
                };

                foreach (KeyValuePair<string, string> link in links)
                {
                    page.SecondaryPages.Add(link.Key, link.Value);
                }

                list.Add(page);
            }
        }
    }

    private static LinkExtractionMode GetLinkExtractionMode(string markdown)
    {
        // Prefer heading links if any line matches the heading link pattern
        string[] lines = markdown.Split(["\r\n", "\n", "\r"], StringSplitOptions.None);
        foreach (string line in lines)
        {
            if (line.StartsWith("## ["))
            {
                return LinkExtractionMode.Headings;
            }

            if (line.StartsWith("+ [") || line.StartsWith("- [") || line.StartsWith("* ["))
            {
                return LinkExtractionMode.List;
            }
        }

        return LinkExtractionMode.None;
    }

    private sealed class PrimaryPage
    {
        public string Path { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string Markdown { get; set; } = string.Empty;

        public OrderedDictionary SecondaryPages { get; set; } = [];
    }
}
