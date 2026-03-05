using FluentAssertions;
using NUnit.Framework;
using PlaywrightFramework.Fixtures;
using PlaywrightFramework.Pages;

namespace PlaywrightFramework.Tests;

public class GoogleSearchTests : BaseTest
{
    [Test]
    public async Task Search_Should_Show_Results()
    {
        var google = new GooglePage(Page);

        await google.GoToAsync();
        await google.SearchAsync("Playwright .NET");

        Page.Url.Should().Contain("search");
        (await Page.TitleAsync()).Should().Contain("Playwright");
    }
}
