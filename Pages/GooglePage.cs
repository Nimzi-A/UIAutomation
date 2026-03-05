using Microsoft.Playwright;
using PlaywrightFramework.Utils;

namespace PlaywrightFramework.Pages;

public class GooglePage
{
    private readonly IPage _page;
    public GooglePage(IPage page) => _page = page;

    private ILocator SearchBox => _page.Locator("textarea[name='q'], input[name='q']");

    public async Task GoToAsync()
    {
        await _page.GotoAsync(ConfigReader.BaseUrl);

        // Handle Google consent or language screen if it appears
        var acceptButton = _page.Locator("button:has-text('Accept all')");

        if (await acceptButton.IsVisibleAsync())
        {
            await acceptButton.ClickAsync();
        }

        // Wait until search box appears
        await _page.Locator("textarea[name='q']").WaitForAsync();
    }

    public async Task SearchAsync(string text)
    {
        await SearchBox.FillAsync(text);
        await SearchBox.PressAsync("Enter");
    }
}