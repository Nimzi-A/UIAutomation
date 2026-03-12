using FluentAssertions;
using NUnit.Framework;
using UIAutomationFramework.Fixtures;
using UIAutomationFramework.Pages;

namespace UIAutomationFramework.Tests;

public class LoginTests : BaseTest
{
    [Test]
    [Category("Smoke")]
    public async Task Valid_Login_Should_Succeed()
    {
        var loginPage = new LoginPage(Page);

        await loginPage.NavigateAsync();
        await loginPage.LoginAndWaitForMessageAsync("tomsmith", "SuperSecretPassword!");
        var messageText = await loginPage.GetFlashMessageAsync();

        messageText.Should().Contain("You logged into a secure area");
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
