using Microsoft.Playwright;
using UIAutomationFramework.Utils;

namespace UIAutomationFramework.Pages;

public class LoginPage
{
    private readonly IPage _page;

    public LoginPage(IPage page)
    {
        _page = page;
    }

    // Locators
    private ILocator Username => _page.Locator("#username");
    private ILocator Password => _page.Locator("#password");
    private ILocator LoginButton => _page.Locator("button[type='submit']");
    private ILocator FlashMessage => _page.Locator("#flash");

    // Navigation
    public async Task NavigateAsync()
    {
        await _page.GotoAsync(ConfigReader.BaseUrl + "/login");
    }

    // Actions
    public async Task LoginAsync(string username, string password)
    {
        await Username.FillAsync(username);
        await Password.FillAsync(password);
        await LoginButton.ClickAsync();
    }

    // Validations / getters
    public async Task<string> GetFlashMessageAsync()
    {
        // Flash message can take a moment to appear
        await FlashMessage.WaitForAsync();
        return await FlashMessage.InnerTextAsync();
    }
}