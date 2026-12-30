// This file is part of the Genova project licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for more information.

using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using FluentAssertions;
using Genova.Common.Execution;
using Genova.Common.Websites;
using Genova.ExamineRoomCom.Html;
using Moq;

namespace Genova.ExamineRoomCom.UnitTests.Html;

public class DetailsWrapper_Tests
{
    [Fact]
    public async Task Modify_should_replace_tips_with_details_and_preserve_the_list_and_surrounding_content()
    {
        // Arrange
        IDocument document = await new HtmlParser().ParseDocumentAsync("""
            <main>
              <p>Before.</p>
              <p>::: TIPS :::</p>
              <p>Non-spoiler tips.</p>
              <p>Here are my tips for playing Colossal Cave Adventure:</p>
              <ul><li>Read the instructions and ask for <code>HELP</code>.</li></ul>
              <p>Finally, keep exploring.</p>
              <p>::: /TIPS :::</p>
              <p>After.</p>
            </main>
            """);
        IElement main = document.QuerySelector("main")!;
        IElement[] original = main.Children.ToArray();
        DetailsWrapper modifier = new();
        modifier.Initialize(Mock.Of<IExecutionContext>(), Mock.Of<IWebsite>());

        // Act
        modifier.Modify(document);

        // Assert
        IElement details = main.QuerySelectorAll("details").Should().ContainSingle().Which;
        main.Children.Should().Equal(original[0], details, original[7]);
        IElement summary = details.QuerySelector("summary")!;
        summary.InnerHtml.Should().Be("Non-spoiler tips.");
        details.Children.Should().Equal(summary, original[3], original[4], original[5]);
        details.QuerySelector("ul > li > code")!.TextContent.Should().Be("HELP");
    }

    [Fact]
    public async Task Modify_should_preserve_inline_markup_and_handle_separate_tips_blocks()
    {
        // Arrange
        IDocument document = await new HtmlParser().ParseDocumentAsync("""
            <p>::: TIPS :::</p><p><em>Hints</em></p><p>One</p><p>::: /TIPS :::</p>
            <p>::: OTHER :::</p>
            <p>::: TIPS :::</p><p>More hints</p><p>Two</p><p>::: /TIPS :::</p>
            """);

        // Act
        new DetailsWrapper().Modify(document);

        // Assert
        document.Body!.Children.Select(e => e.InnerHtml).Should().Equal(
            "<summary><em>Hints</em></summary><p>One</p>",
            "::: OTHER :::",
            "<summary>More hints</summary><p>Two</p>");
    }

    [Fact]
    public async Task Modify_should_wrap_adjacent_game_tips_and_spoilers_blocks_separately()
    {
        // Arrange
        IDocument document = await new HtmlParser().ParseDocumentAsync("""
            <p>::: GAME :::</p>
            <p>How I played the game.</p>
            <p>I used <a href="/emulator">an emulator</a>.</p>
            <p>::: /GAME :::</p>
            <p>::: TIPS :::</p>
            <p>Non-spoiler tips.</p>
            <ul><li>Read the instructions.</li></ul>
            <p>::: /TIPS :::</p>
            <p>::: SPOILERS :::</p>
            <p>Some spoiler tips.</p>
            <p>Watch out for the <em>thief</em>.</p>
            <p>::: /SPOILERS :::</p>
            """);

        // Act
        new DetailsWrapper().Modify(document);

        // Assert
        document.Body!.Children.Select(e => e.LocalName).Should().Equal("details", "details", "details");
        document.QuerySelectorAll("details.spoilers").Should().ContainSingle()
            .Which.Should().BeSameAs(document.Body.LastElementChild);
        document.QuerySelectorAll("details > summary").Select(e => e.TextContent)
            .Should().Equal("How I played the game.", "Non-spoiler tips.", "Some spoiler tips.");
        document.QuerySelector("details:first-child > p > a")!.GetAttribute("href").Should().Be("/emulator");
        document.QuerySelector("details:nth-child(2) > ul > li")!.TextContent.Should().Be("Read the instructions.");
        document.QuerySelector("details:last-child > p > em")!.TextContent.Should().Be("thief");
    }

    [Fact]
    public async Task Modify_should_keep_spoiler_tips_readable_without_javascript()
    {
        // Arrange
        IDocument document = await new HtmlParser().ParseDocumentAsync("""
            <p>::: spoilers :::</p>
            <p>Some spoiler tips.</p>
            <p>Here are my tips.</p>
            <ul>
              <li>Watch the <em>thief</em>.</li>
              <li>Try <code>LOOK</code> or read the <a href="/guide">guide</a>.</li>
            </ul>
            <p>Good luck.</p>
            <p>::: /spoilers :::</p>
            """);
        IElement list = document.QuerySelector("ul")!;
        string original = list.OuterHtml;

        // Act
        new DetailsWrapper().Modify(document);

        // Assert
        IElement details = document.QuerySelectorAll("details.spoilers").Should().ContainSingle().Which;
        details.Children.Select(e => e.LocalName).Should().Equal("summary", "p", "ul", "p");
        details.Children[2].OuterHtml.Should().Be(original);
        details.QuerySelector("button, [hidden]").Should().BeNull();
    }

    [Theory]
    [InlineData("<p>No markers.</p>")]
    [InlineData("<p>::: SPOILERS :::</p><p>Hints</p><p>::: /TIPS :::</p>")]
    [InlineData("<p>::: GAME :::</p><p>Game</p><p>::: /TIPS :::</p>")]
    [InlineData("<p>::: TIPS :::</p><p>Hints</p><p>::: /GAME :::</p>")]
    [InlineData("<p>::: TIPS :::</p><p>Missing end.</p>")]
    [InlineData("<p>Missing start.</p><p>::: /TIPS :::</p>")]
    [InlineData("<p>::: TIPS :::</p><p>::: /TIPS :::</p>")]
    [InlineData("<p>::: TIPS :::</p><p>Hints</p><div><p>::: /TIPS :::</p></div>")]
    public async Task Modify_should_leave_content_unchanged_without_a_valid_block(string html)
    {
        // Arrange
        IDocument document = await new HtmlParser().ParseDocumentAsync(html);
        string original = document.Body!.InnerHtml;

        // Act
        new DetailsWrapper().Modify(document);

        // Assert
        document.Body.InnerHtml.Should().Be(original);
    }
}
