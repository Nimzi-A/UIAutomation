using NUnit.Framework;
using UIAutomationFramework.Pages;
using UIAutomationFramework.Utils;

using UIAutomationFramework.Fixtures;

namespace UIAutomationFramework.Tests
{
    public class DropdownTests : BaseTest
    {
        [Test]
        [Category("Regression")]
        public async Task SelectDropdownOption()
        {
            var dropdownPage = new DropdownPage(Page);

            await Page.GotoAsync(ConfigReader.BaseUrl + "/dropdown");

            await dropdownPage.SelectOption("Option 1");

            var selectedValue = await Page.Locator("#dropdown").InputValueAsync();

            Assert.That(selectedValue, Is.EqualTo("1"));
        }
    }
}