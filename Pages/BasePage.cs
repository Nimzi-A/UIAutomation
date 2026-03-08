using Microsoft.Playwright;

namespace UIAutomationFramework.Pages
{
    public abstract class BasePage
    {
        protected readonly IPage Page;

        protected BasePage(IPage page)
        {
            Page = page;
        }
    }
}
