// This file is part of the Genova project licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for more information.

using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using FluentAssertions;
using Genova.ExamineRoomCom.Html;

namespace Genova.ExamineRoomCom.UnitTests.Html;

public class NoWrapModifier_Tests
{
    [Theory]
    [InlineData("p")]
    [InlineData("li")]
    [InlineData("h1")]
    [InlineData("h2")]
    [InlineData("h3")]
    [InlineData("h4")]
    [InlineData("h5")]
    [InlineData("h6")]
    public async Task Modify_should_wrap_TRS_80_in_supported_elements(string tag)
    {
        IDocument document = await new HtmlParser().ParseDocumentAsync(
            $"<main><article><{tag}>I played this on a TRS-80 computer.</{tag}></article></main>");

        new NoWrapModifier().Modify(document);

        document.QuerySelector(tag)!.InnerHtml.Should().Be(
            """I played this on a <span class="nowrap">TRS-80</span> computer.""");
    }

    [Fact]
    public async Task Modify_should_wrap_each_occurrence_once_and_preserve_inline_markup()
    {
        IDocument document = await new HtmlParser().ParseDocumentAsync("""
            <main><ul><li><p>TRS-80 &amp; TRS-80 <a href="/TRS-80"><em>TRS-80</em></a></p></li></ul></main>
            """);
        IElement link = document.QuerySelector("a")!;
        NoWrapModifier modifier = new();

        modifier.Modify(document);
        modifier.Modify(document);

        document.QuerySelectorAll("p > span.nowrap").Should().HaveCount(2);
        document.QuerySelector("a").Should().BeSameAs(link);
        link.GetAttribute("href").Should().Be("/TRS-80");
        link.QuerySelector("em > span.nowrap")!.TextContent.Should().Be("TRS-80");
        document.QuerySelectorAll("span.nowrap").Should().HaveCount(3);
        document.QuerySelector("p")!.TextContent.Should().Be("TRS-80 & TRS-80 TRS-80");
    }

    [Theory]
    [InlineData("<p>TRS-80</p>")]
    [InlineData("<div><main><p>TRS-80</p></main></div>")]
    [InlineData("<header><h1>TRS-80</h1></header><main><div>TRS-80</div></main><footer><p>TRS-80</p></footer>")]
    [InlineData("<main><p title='TRS-80'>trs-80<!-- TRS-80 --></p></main>")]
    public async Task Modify_should_leave_unmatched_content_unchanged(string html)
    {
        IDocument document = await new HtmlParser().ParseDocumentAsync(html);
        string original = document.Body!.InnerHtml;

        new NoWrapModifier().Modify(document);

        document.Body.InnerHtml.Should().Be(original);
    }
}
