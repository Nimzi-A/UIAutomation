using Microsoft.Playwright;
using UIAutomationFramework.Utils;

namespace UIAutomationFramework.Pages;

public class LoginPage : BasePage
{
    public LoginPage(IPage page) : base(page)
    {
    }

    // Locators
    private ILocator Username => Page.Locator("#username");
    private ILocator Password => Page.Locator("#password");
    private ILocator LoginButton => Page.Locator("button[type='submit']");
    private ILocator FlashMessage => Page.Locator("#flash");

    // Navigation
    public async Task NavigateAsync()
    {
        await Page.GotoAsync(ConfigReader.BaseUrl + "/login");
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

    public async Task LoginAndWaitForMessageAsync(string username, string password)
    {
        await LoginAsync(username, password);
        await FlashMessage.WaitForAsync();
    }
}
