using Microsoft.Playwright;

namespace UIAutomationFramework.Pages
{
    public class DropdownPage : BasePage
    {
        private readonly ILocator dropdown;

        public DropdownPage(IPage page) : base(page)
        {
            dropdown = page.Locator("#dropdown");
        }

        public async Task SelectOption(string option)
        {
            await dropdown.SelectOptionAsync(new SelectOptionValue { Label = option });
        }
    }
}
