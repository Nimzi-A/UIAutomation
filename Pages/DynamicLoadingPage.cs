using Microsoft.Playwright;
using UIAutomationFramework.Utils;
using System.Threading.Tasks;

namespace UIAutomationFramework.Pages
{
    public class DynamicLoadingPage : BasePage
    {
        private readonly ILocator startButton;
        private readonly ILocator resultText;

        public DynamicLoadingPage(IPage page) : base(page)
        {
            startButton = page.Locator("#start button");
            resultText = page.Locator("#finish");
        }

        public async Task Navigate()
        {
            await Page.GotoAsync(ConfigReader.BaseUrl + "/dynamic_loading/1");
        }

        public async Task ClickStart()
        {
            await startButton.ClickAsync();
        }

        public async Task<string> GetResultText()
        {
            await resultText.WaitForAsync(new()
            {
                State = WaitForSelectorState.Visible
            });

            return await resultText.InnerTextAsync();
        }
    }
}