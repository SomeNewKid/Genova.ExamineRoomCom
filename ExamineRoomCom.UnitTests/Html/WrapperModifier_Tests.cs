// This file is part of the Genova project licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for more information.

using AngleSharp.Dom;
using FluentAssertions;
using Genova.Common.Execution;
using Genova.Common.Websites;
using Genova.ExamineRoomCom.Html;

namespace Genova.ExamineRoomCom.UnitTests.Html;

public class WrapperModifier_Tests : Modifier_Tests
{
    [Fact]
    public async Task Modify_should_not_throw_if_article_missing()
    {
        // Arrange
        string html = """
            <!DOCTYPE html>
            <html lang="en">
              <body>
                <main>
                  <h1>No Article</h1>
                </main>
              </body>
            </html>
            """;
        IDocument document = await ParseHtmlAsync(html);

        IExecutionContext executionContext = MockExecutionContextWithPathAndQuery("/foundations/category/123");
        IWebsite website = MockWebsite("Grubenwald");

        // Act & Assert
        WrapperModifier modifier = new();
        modifier.Initialize(executionContext, website);
        modifier.Invoking(m => m.Modify(document)).Should().NotThrow();
    }

    [Fact]
    public async Task Modify_should_use_an_empty_div_if_the_instruction_has_no_attributes()
    {
        // Arrange
        string html = """
            <!DOCTYPE html>
            <html lang="en">
              <body>
                <main>
                  <h1>No Article</h1>
                  <p>Before the wrapper.</p>
                  <p>::: WRAPPER :::</p>
                  <p>First paragraph.</p>
                  <p>Second paragraph.</p>
                  <p>::: /WRAPPER :::</p>
                  <p>After the wrapper.</p>
                  <p>::: OTHER INSTRUCTION :::</p>
                </main>
              </body>
            </html>
            """;
        IDocument document = await ParseHtmlAsync(html);

        IExecutionContext executionContext = MockExecutionContextWithPathAndQuery("/foundations/category/123");
        IWebsite website = MockWebsite("Grubenwald");

        // Act & Assert
        WrapperModifier modifier = new();
        modifier.Initialize(executionContext, website);
        modifier.Modify(document);

        // Assert
        /*
            <!DOCTYPE html>
            <html lang="en">
              <body>
                <main>
                  <h1>No Article</h1>
                  <p>Before the wrapper.</p>
                  <div>
                    <p>First paragraph.</p>
                    <p>Second paragraph.</p>
                  <div>
                  <p>After the wrapper.</p>
                  <p>::: OTHER INSTRUCTION :::</p>
                </main>
              </body>
            </html>
         */

        // Assert

        // (1) There is no paragraph containing "::: WRAPPER :::" content.
        document.QuerySelectorAll("p")
            .Should()
            .NotContain(p => p.TextContent.Contains("::: WRAPPER :::", StringComparison.OrdinalIgnoreCase));

        // (2) There is no paragraph containing "::: /WRAPPER :::" content.
        document.QuerySelectorAll("p")
            .Should()
            .NotContain(p => p.TextContent.Contains("::: /WRAPPER :::", StringComparison.OrdinalIgnoreCase));

        // (3) There remains a paragraph containing "::: OTHER INSTRUCTION :::" content.
        document.QuerySelectorAll("p")
            .Should()
            .ContainSingle(p => p.TextContent.Contains("::: OTHER INSTRUCTION :::", StringComparison.OrdinalIgnoreCase));

        // (4) The <p>First paragraph.</p> and <p>Second paragraph.</p> elements are children of a <div> element.
        IElement? div = document.QuerySelector("main > div");
        div.Should().NotBeNull();

        div!.Children.OfType<IElement>().Single(e => e.TagName == "P" && e.TextContent.Trim() == "First paragraph.").Should().NotBeNull();
        div.Children.OfType<IElement>().Single(e => e.TagName == "P" && e.TextContent.Trim() == "Second paragraph.").Should().NotBeNull();

        // (5) The <div> element is after the <p>Before the wrapper.</p> element and before the <p>After the wrapper.</p> element.
        IElement? main = document.QuerySelector("main");
        main.Should().NotBeNull();

        var mainChildren = main!.Children.ToList();
        IElement? beforeP = mainChildren.FirstOrDefault(e => e is IElement el && el.TagName == "P" && el.TextContent.Trim() == "Before the wrapper.");
        IElement? afterP = mainChildren.FirstOrDefault(e => e is IElement el && el.TagName == "P" && el.TextContent.Trim() == "After the wrapper.");
        IElement? divInMain = mainChildren.FirstOrDefault(e => e is IElement el && el.TagName == "DIV");

        beforeP.Should().NotBeNull();
        afterP.Should().NotBeNull();
        divInMain.Should().NotBeNull();

        int beforeIdx = mainChildren.IndexOf(beforeP!);
        int divIdx = mainChildren.IndexOf(divInMain!);
        int afterIdx = mainChildren.IndexOf(afterP!);

        divIdx.Should().BeGreaterThan(beforeIdx);
        divIdx.Should().BeLessThan(afterIdx);
    }

    [Fact]
    public async Task Modify_should_use_a_wrapper_with_the_specified_id()
    {
        // Arrange
        string html = """
            <!DOCTYPE html>
            <html lang="en">
              <body>
                <main>
                  <h1>No Article</h1>
                  <p>Before the wrapper.</p>
                  <p>::: WRAPPER id="my-wrapper" :::</p>
                  <p>First paragraph.</p>
                  <p>Second paragraph.</p>
                  <p>::: /WRAPPER :::</p>
                  <p>After the wrapper.</p>
                  <p>::: OTHER INSTRUCTION :::</p>
                </main>
              </body>
            </html>
            """;
        IDocument document = await ParseHtmlAsync(html);

        IExecutionContext executionContext = MockExecutionContextWithPathAndQuery("/foundations/category/123");
        IWebsite website = MockWebsite("Grubenwald");

        // Act & Assert
        WrapperModifier modifier = new();
        modifier.Initialize(executionContext, website);
        modifier.Modify(document);

        // Assert
        /*
            <!DOCTYPE html>
            <html lang="en">
              <body>
                <main>
                  <h1>No Article</h1>
                  <p>Before the wrapper.</p>
                  <div id="my-wrapper">
                    <p>First paragraph.</p>
                    <p>Second paragraph.</p>
                  <div>
                  <p>After the wrapper.</p>
                  <p>::: OTHER INSTRUCTION :::</p>
                </main>
              </body>
            </html>
         */

        // Assert

        // (1) There is no paragraph containing "::: WRAPPER :::" content.
        document.QuerySelectorAll("p")
            .Should()
            .NotContain(p => p.TextContent.Contains("::: WRAPPER :::", StringComparison.OrdinalIgnoreCase));

        // (2) There is no paragraph containing "::: /WRAPPER :::" content.
        document.QuerySelectorAll("p")
            .Should()
            .NotContain(p => p.TextContent.Contains("::: /WRAPPER :::", StringComparison.OrdinalIgnoreCase));

        // (3) There remains a paragraph containing "::: OTHER INSTRUCTION :::" content.
        document.QuerySelectorAll("p")
            .Should()
            .ContainSingle(p => p.TextContent.Contains("::: OTHER INSTRUCTION :::", StringComparison.OrdinalIgnoreCase));

        // (4) The <p>First paragraph.</p> and <p>Second paragraph.</p> elements are children of a <div> element.
        IElement? div = document.QuerySelector("main > div");
        div.Should().NotBeNull();

        div!.Children.OfType<IElement>().Single(e => e.TagName == "P" && e.TextContent.Trim() == "First paragraph.").Should().NotBeNull();
        div.Children.OfType<IElement>().Single(e => e.TagName == "P" && e.TextContent.Trim() == "Second paragraph.").Should().NotBeNull();

        div.GetAttribute("id").Should().Be("my-wrapper");

        // (5) The <div> element is after the <p>Before the wrapper.</p> element and before the <p>After the wrapper.</p> element.
        IElement? main = document.QuerySelector("main");
        main.Should().NotBeNull();

        var mainChildren = main!.Children.ToList();
        IElement? beforeP = mainChildren.FirstOrDefault(e => e is IElement el && el.TagName == "P" && el.TextContent.Trim() == "Before the wrapper.");
        IElement? afterP = mainChildren.FirstOrDefault(e => e is IElement el && el.TagName == "P" && el.TextContent.Trim() == "After the wrapper.");
        IElement? divInMain = mainChildren.FirstOrDefault(e => e is IElement el && el.TagName == "DIV");

        beforeP.Should().NotBeNull();
        afterP.Should().NotBeNull();
        divInMain.Should().NotBeNull();

        int beforeIdx = mainChildren.IndexOf(beforeP!);
        int divIdx = mainChildren.IndexOf(divInMain!);
        int afterIdx = mainChildren.IndexOf(afterP!);

        divIdx.Should().BeGreaterThan(beforeIdx);
        divIdx.Should().BeLessThan(afterIdx);
    }

    [Fact]
    public async Task Modify_should_use_a_wrapper_with_the_specified_class()
    {
        // Arrange
        string html = """
            <!DOCTYPE html>
            <html lang="en">
              <body>
                <main>
                  <h1>No Article</h1>
                  <p>Before the wrapper.</p>
                  <p>::: WRAPPER class="reading-area" :::</p>
                  <p>First paragraph.</p>
                  <p>Second paragraph.</p>
                  <p>::: /WRAPPER :::</p>
                  <p>After the wrapper.</p>
                  <p>::: OTHER INSTRUCTION :::</p>
                </main>
              </body>
            </html>
            """;
        IDocument document = await ParseHtmlAsync(html);

        IExecutionContext executionContext = MockExecutionContextWithPathAndQuery("/foundations/category/123");
        IWebsite website = MockWebsite("Grubenwald");

        // Act & Assert
        WrapperModifier modifier = new();
        modifier.Initialize(executionContext, website);
        modifier.Modify(document);

        // Assert
        /*
            <!DOCTYPE html>
            <html lang="en">
              <body>
                <main>
                  <h1>No Article</h1>
                  <p>Before the wrapper.</p>
                  <div class="reading-area">
                    <p>First paragraph.</p>
                    <p>Second paragraph.</p>
                  <div>
                  <p>After the wrapper.</p>
                  <p>::: OTHER INSTRUCTION :::</p>
                </main>
              </body>
            </html>
         */

        // Assert

        // (1) There is no paragraph containing "::: WRAPPER :::" content.
        document.QuerySelectorAll("p")
            .Should()
            .NotContain(p => p.TextContent.Contains("::: WRAPPER :::", StringComparison.OrdinalIgnoreCase));

        // (2) There is no paragraph containing "::: /WRAPPER :::" content.
        document.QuerySelectorAll("p")
            .Should()
            .NotContain(p => p.TextContent.Contains("::: /WRAPPER :::", StringComparison.OrdinalIgnoreCase));

        // (3) There remains a paragraph containing "::: OTHER INSTRUCTION :::" content.
        document.QuerySelectorAll("p")
            .Should()
            .ContainSingle(p => p.TextContent.Contains("::: OTHER INSTRUCTION :::", StringComparison.OrdinalIgnoreCase));

        // (4) The <p>First paragraph.</p> and <p>Second paragraph.</p> elements are children of a <div> element.
        IElement? div = document.QuerySelector("main > div");
        div.Should().NotBeNull();

        div!.Children.OfType<IElement>().Single(e => e.TagName == "P" && e.TextContent.Trim() == "First paragraph.").Should().NotBeNull();
        div.Children.OfType<IElement>().Single(e => e.TagName == "P" && e.TextContent.Trim() == "Second paragraph.").Should().NotBeNull();

        div.GetAttribute("class").Should().Be("reading-area");

        // (5) The <div> element is after the <p>Before the wrapper.</p> element and before the <p>After the wrapper.</p> element.
        IElement? main = document.QuerySelector("main");
        main.Should().NotBeNull();

        var mainChildren = main!.Children.ToList();
        IElement? beforeP = mainChildren.FirstOrDefault(e => e is IElement el && el.TagName == "P" && el.TextContent.Trim() == "Before the wrapper.");
        IElement? afterP = mainChildren.FirstOrDefault(e => e is IElement el && el.TagName == "P" && el.TextContent.Trim() == "After the wrapper.");
        IElement? divInMain = mainChildren.FirstOrDefault(e => e is IElement el && el.TagName == "DIV");

        beforeP.Should().NotBeNull();
        afterP.Should().NotBeNull();
        divInMain.Should().NotBeNull();

        int beforeIdx = mainChildren.IndexOf(beforeP!);
        int divIdx = mainChildren.IndexOf(divInMain!);
        int afterIdx = mainChildren.IndexOf(afterP!);

        divIdx.Should().BeGreaterThan(beforeIdx);
        divIdx.Should().BeLessThan(afterIdx);
    }

    [Fact]
    public async Task Modify_should_use_a_wrapper_with_the_specified_id_and_class()
    {
        // Arrange
        string html = """
            <!DOCTYPE html>
            <html lang="en">
              <body>
                <main>
                  <h1>No Article</h1>
                  <p>Before the wrapper.</p>
                  <p>::: WRAPPER id="my-wrapper" class="reading-area" :::</p>
                  <p>First paragraph.</p>
                  <p>Second paragraph.</p>
                  <p>::: /WRAPPER :::</p>
                  <p>After the wrapper.</p>
                  <p>::: OTHER INSTRUCTION :::</p>
                </main>
              </body>
            </html>
            """;
        IDocument document = await ParseHtmlAsync(html);

        IExecutionContext executionContext = MockExecutionContextWithPathAndQuery("/foundations/category/123");
        IWebsite website = MockWebsite("Grubenwald");

        // Act & Assert
        WrapperModifier modifier = new();
        modifier.Initialize(executionContext, website);
        modifier.Modify(document);

        // Assert
        /*
            <!DOCTYPE html>
            <html lang="en">
              <body>
                <main>
                  <h1>No Article</h1>
                  <p>Before the wrapper.</p>
                  <div id="my-wrapper" class="reading-area">
                    <p>First paragraph.</p>
                    <p>Second paragraph.</p>
                  <div>
                  <p>After the wrapper.</p>
                  <p>::: OTHER INSTRUCTION :::</p>
                </main>
              </body>
            </html>
         */

        // Assert

        // (1) There is no paragraph containing "::: WRAPPER :::" content.
        document.QuerySelectorAll("p")
            .Should()
            .NotContain(p => p.TextContent.Contains("::: WRAPPER :::", StringComparison.OrdinalIgnoreCase));

        // (2) There is no paragraph containing "::: /WRAPPER :::" content.
        document.QuerySelectorAll("p")
            .Should()
            .NotContain(p => p.TextContent.Contains("::: /WRAPPER :::", StringComparison.OrdinalIgnoreCase));

        // (3) There remains a paragraph containing "::: OTHER INSTRUCTION :::" content.
        document.QuerySelectorAll("p")
            .Should()
            .ContainSingle(p => p.TextContent.Contains("::: OTHER INSTRUCTION :::", StringComparison.OrdinalIgnoreCase));

        // (4) The <p>First paragraph.</p> and <p>Second paragraph.</p> elements are children of a <div> element.
        IElement? div = document.QuerySelector("main > div");
        div.Should().NotBeNull();

        div!.Children.OfType<IElement>().Single(e => e.TagName == "P" && e.TextContent.Trim() == "First paragraph.").Should().NotBeNull();
        div.Children.OfType<IElement>().Single(e => e.TagName == "P" && e.TextContent.Trim() == "Second paragraph.").Should().NotBeNull();

        div.GetAttribute("id").Should().Be("my-wrapper");
        div.GetAttribute("class").Should().Be("reading-area");

        // (5) The <div> element is after the <p>Before the wrapper.</p> element and before the <p>After the wrapper.</p> element.
        IElement? main = document.QuerySelector("main");
        main.Should().NotBeNull();

        var mainChildren = main!.Children.ToList();
        IElement? beforeP = mainChildren.FirstOrDefault(e => e is IElement el && el.TagName == "P" && el.TextContent.Trim() == "Before the wrapper.");
        IElement? afterP = mainChildren.FirstOrDefault(e => e is IElement el && el.TagName == "P" && el.TextContent.Trim() == "After the wrapper.");
        IElement? divInMain = mainChildren.FirstOrDefault(e => e is IElement el && el.TagName == "DIV");

        beforeP.Should().NotBeNull();
        afterP.Should().NotBeNull();
        divInMain.Should().NotBeNull();

        int beforeIdx = mainChildren.IndexOf(beforeP!);
        int divIdx = mainChildren.IndexOf(divInMain!);
        int afterIdx = mainChildren.IndexOf(afterP!);

        divIdx.Should().BeGreaterThan(beforeIdx);
        divIdx.Should().BeLessThan(afterIdx);
    }

    [Fact]
    public async Task Modify_should_handle_multiple_wrapper_blocks()
    {
        // Arrange
        string html = """
        <!DOCTYPE html>
        <html lang="en">
          <body>
            <main>
              <h1>Multiple Wrappers</h1>
              <p>Before first wrapper.</p>
              <p>::: WRAPPER class="first" :::</p>
              <p>First paragraph A.</p>
              <p>First paragraph B.</p>
              <p>::: /WRAPPER :::</p>
              <p>Between wrappers.</p>
              <p>::: WRAPPER id="second" :::</p>
              <p>Second paragraph A.</p>
              <p>::: /WRAPPER :::</p>
              <p>After second wrapper.</p>
            </main>
          </body>
        </html>
        """;
        IDocument document = await ParseHtmlAsync(html);

        IExecutionContext executionContext = MockExecutionContextWithPathAndQuery("/multiple/wrappers");
        IWebsite website = MockWebsite("Grubenwald");

        // Act
        WrapperModifier modifier = new();
        modifier.Initialize(executionContext, website);
        modifier.Modify(document);

        // Assert

        // (1) No wrapper instruction paragraphs remain.
        document.QuerySelectorAll("p")
            .Should()
            .NotContain(p => p.TextContent.Contains("::: WRAPPER :::", StringComparison.OrdinalIgnoreCase));

        document.QuerySelectorAll("p")
            .Should()
            .NotContain(p => p.TextContent.Contains("::: /WRAPPER :::", StringComparison.OrdinalIgnoreCase));

        // (2) There are two wrapper <div> elements directly under <main>.
        var divs = document.QuerySelectorAll("main > div").ToList();
        divs.Should().HaveCount(2);

        // (3) First div has class="first" and contains the two first paragraphs.
        IElement firstDiv = divs[0];
        firstDiv.GetAttribute("class").Should().Be("first");
        firstDiv.Children.OfType<IElement>().Single(e => e.TagName == "P" && e.TextContent.Trim() == "First paragraph A.").Should().NotBeNull();
        firstDiv.Children.OfType<IElement>().Single(e => e.TagName == "P" && e.TextContent.Trim() == "First paragraph B.").Should().NotBeNull();

        // (4) Second div has id="second" and contains the second paragraph.
        IElement secondDiv = divs[1];
        secondDiv.GetAttribute("id").Should().Be("second");
        secondDiv.Children.OfType<IElement>().Single(e => e.TagName == "P" && e.TextContent.Trim() == "Second paragraph A.").Should().NotBeNull();

        // (5) The order in <main> should be: beforeP, firstDiv, betweenP, secondDiv, afterP
        IElement? main = document.QuerySelector("main");
        main.Should().NotBeNull();

        var mainChildren = main!.Children.ToList();
        IElement? beforeP = mainChildren.FirstOrDefault(e => e is IElement el && el.TagName == "P" && el.TextContent.Trim() == "Before first wrapper.");
        IElement? betweenP = mainChildren.FirstOrDefault(e => e is IElement el && el.TagName == "P" && el.TextContent.Trim() == "Between wrappers.");
        IElement? afterP = mainChildren.FirstOrDefault(e => e is IElement el && el.TagName == "P" && el.TextContent.Trim() == "After second wrapper.");
        IElement? firstDivInMain = mainChildren.FirstOrDefault(e => e is IElement el && el.TagName == "DIV" && ((IElement)el).GetAttribute("class") == "first");
        IElement? secondDivInMain = mainChildren.FirstOrDefault(e => e is IElement el && el.TagName == "DIV" && ((IElement)el).GetAttribute("id") == "second");

        beforeP.Should().NotBeNull();
        betweenP.Should().NotBeNull();
        afterP.Should().NotBeNull();
        firstDivInMain.Should().NotBeNull();
        secondDivInMain.Should().NotBeNull();

        int beforeIdx = mainChildren.IndexOf(beforeP!);
        int firstDivIdx = mainChildren.IndexOf(firstDivInMain!);
        int betweenIdx = mainChildren.IndexOf(betweenP!);
        int secondDivIdx = mainChildren.IndexOf(secondDivInMain!);
        int afterIdx = mainChildren.IndexOf(afterP!);

        firstDivIdx.Should().BeGreaterThan(beforeIdx);
        firstDivIdx.Should().BeLessThan(betweenIdx);

        secondDivIdx.Should().BeGreaterThan(betweenIdx);
        secondDivIdx.Should().BeLessThan(afterIdx);
    }
}
