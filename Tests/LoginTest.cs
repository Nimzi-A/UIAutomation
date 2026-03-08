using FluentAssertions;
using NUnit.Framework;
using UIAutomationFramework.Fixtures;

using UIAutomationFramework.Pages;
using UIAutomationFramework.Utils;

namespace UIAutomationFramework.Tests;

public class LoginTests : BaseTest
{
    [Test]
    [Category("Smoke")]
    public async Task Valid_Login_Should_Succeed()
    {
        await Page.GotoAsync(ConfigReader.BaseUrl + "/login");

        var username = Page.Locator("#username");
        var password = Page.Locator("#password");
        var loginButton = Page.Locator("button[type='submit']");
        var flashMessage = Page.Locator("#flash");

        await username.FillAsync("tomsmith");
        await password.FillAsync("SuperSecretPassword!");

        await loginButton.ClickAsync();

        var messageText = await flashMessage.InnerTextAsync();

        messageText.Should().Contain("You logged into a secure area");

        // Intentionally failing to demonstrate screenshot capture
        // Assert.Fail("Intentional failure to demonstrate screenshot capture.");

    }

    [Test]
    [Category("Regression")]
    public async Task Login_Should_Fail_With_Invalid_Username()
    {
        var loginPage = new LoginPage(Page);

        await loginPage.NavigateAsync();
        await loginPage.LoginAsync("invalidUser", "SuperSecretPassword!");
        var errorMessage = await loginPage.GetFlashMessageAsync();
        Assert.That(errorMessage, Does.Contain("Your username is invalid!"));
    }

    [Test]
    [Category("Regression")]
    public async Task Login_Should_Fail_With_Invalid_Password()
    {
        var loginPage = new LoginPage(Page);

        await loginPage.NavigateAsync();
        await loginPage.LoginAsync("tomsmith", "wrongPassword");
        var errorMessage = await loginPage.GetFlashMessageAsync();
        Assert.That(errorMessage, Does.Contain("Your password is invalid!"));
    }

    [Test]
    [Category("Regression")]
    public async Task Login_Should_Fail_With_Empty_Credentials()
    {
        var loginPage = new LoginPage(Page);

        await loginPage.NavigateAsync();
        await loginPage.LoginAsync("", "");
        var errorMessage = await loginPage.GetFlashMessageAsync();
        Assert.That(errorMessage, Does.Contain("Your username is invalid!"));
    }
}