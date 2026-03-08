using Microsoft.Playwright;

namespace UIAutomationFramework.Pages
{
    public class CheckboxesPage : BasePage
    {
        private readonly ILocator checkbox1;
        private readonly ILocator checkbox2;

        public CheckboxesPage(IPage page) : base(page)
        {
            checkbox1 = page.Locator("input[type='checkbox']").Nth(0);
            checkbox2 = page.Locator("input[type='checkbox']").Nth(1);
        }

        public async Task CheckFirstCheckbox()
        {
            if (!await checkbox1.IsCheckedAsync())
                await checkbox1.CheckAsync();
        }
    }
}