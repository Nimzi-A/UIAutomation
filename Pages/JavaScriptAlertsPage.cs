using Microsoft.Playwright;

namespace UIAutomationFramework.Pages
{
    public class JavaScriptAlertsPage : BasePage
    {
        private readonly ILocator alertButton;

        public JavaScriptAlertsPage(IPage page) : base(page)
        {
            alertButton = page.Locator("text=Click for JS Alert");
        }

        public async Task TriggerAlert()
        {
            await alertButton.ClickAsync();
        }
    }
}