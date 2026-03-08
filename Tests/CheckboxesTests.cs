using NUnit.Framework;
using UIAutomationFramework.Pages;
using UIAutomationFramework.Utils;
using UIAutomationFramework.Fixtures;

namespace UIAutomationFramework.Tests
{
    public class CheckboxesTests : BaseTest
    {
        [Test]
        [Category("Regression")]
        public async Task CheckFirstCheckbox()
        {
            var checkboxesPage = new CheckboxesPage(Page);

            await Page.GotoAsync(ConfigReader.BaseUrl + "/checkboxes");

            await checkboxesPage.CheckFirstCheckbox();

            Assert.That(await Page.Locator("input[type='checkbox']").First.IsCheckedAsync(), Is.True);
        }
    }
}