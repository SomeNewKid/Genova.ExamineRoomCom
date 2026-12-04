// This file is part of the Genova project licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for more information.

using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Text;
using Genova.Common.Execution;
using Genova.Common.Utilities;
using Genova.Common.Websites;
using Genova.ExamineRoomCom.Models;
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

            List<Page> pages = GetPages();

            List<string> locs = [];
            locs.Add(SitemapLoc(domain, "/"));
            locs.Add(SitemapLoc(domain, "/sitemap"));

            foreach (Page page in pages)
            {
                if (!page.Path.StartsWith(ErrorPath, StringComparison.OrdinalIgnoreCase))
                {
                    locs.Add(SitemapLoc(domain, page.Path));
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

            StringBuilder builder = new();
            builder.AppendLine("<h1>Sitemap</h1>");
            builder.AppendLine($"<p class=\"slim\"><a href=\"/\">Home</a></p>");
            builder.AppendLine($"<p class=\"slim\"><a href=\"/notices\">Notices</a></p>");

            Game[] games = GameHelper.GetGames();

            Game[] textGames = games.Where(g => g.Kind.Equals("text", StringComparison.OrdinalIgnoreCase)).ToArray();
            Game[] graphicalGames = games.Where(g => g.Kind.Equals("graphical", StringComparison.OrdinalIgnoreCase)).ToArray();

            ListGames(builder, textGames, "Text adventure games");
            ListGames(builder, graphicalGames, "Graphical adventure games");

            string fragment = builder.ToString();

            string? html = PageRenderer.RenderHtml(executionContext.RequestContext, fragment, query, null, "sitemap");

            return Results.Text(html, "text/html");
        })
        .WithMetadata(new WebsiteRouteInfo(Website.Identifier));
    }

    private static void ListGames(StringBuilder builder, Game[] games, string title)
    {
        if (games.Length == 0)
        {
            return;
        }

        builder.AppendLine($"<h2>{title}</h2>");

        builder.Append("<ul>");

        foreach(Game game in games)
        {
            builder.AppendLine($"<li><a href=\"/{game.Slug}\">{game.Title}</a></li>");
        }

        builder.Append("</ul>");
    }

    private static string SitemapLoc(string domain, string path)
    {
        return $"""
                <url>
                    <loc>https://{domain}{path}</loc>
                </url>
                """;
    }

    private static List<Page> GetPages()
    {
        List<Page> pages = [];

        Game[] games = GameHelper.GetGames();

        foreach (Game game in games)
        {
            AddPage(pages, game);
        }

        AddPages(pages, "/notices");

        return pages;
    }

    private static void AddPage(List<Page> list, Game game)
    {
        Page page = new()
        {
            Path = $"/{game.Slug}",
            Title = game.Title,
        };

        list.Add(page);
    }

    private static void AddPages(List<Page> list, string path)
    {
        string? markdown = PageRenderer.GetMarkdown(path);
        if (!string.IsNullOrWhiteSpace(markdown))
        {
            string? title = MarkdownHelper.ExtractHeading(markdown);

            if (!string.IsNullOrWhiteSpace(title))
            {
                Page page = new()
                {
                    Path = path,
                    Title = title,
                };

                list.Add(page);
            }
        }
    }

    private sealed class Page
    {
        public string Path { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;
    }
}
