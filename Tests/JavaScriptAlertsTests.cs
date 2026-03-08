using NUnit.Framework;
using UIAutomationFramework.Pages;
using UIAutomationFramework.Utils;
using UIAutomationFramework.Fixtures;

namespace UIAutomationFramework.Tests
{
    public class JavaScriptAlertsTests : BaseTest
    {
        [Test]
        [Category("Regression")]
        public async Task AcceptJavaScriptAlert()
        {
            var alertPage = new JavaScriptAlertsPage(Page);

            await Page.GotoAsync(ConfigReader.BaseUrl + "/javascript_alerts");

            Page.Dialog += async (sender, dialog) =>
            {
                await dialog.AcceptAsync();
            };

            await alertPage.TriggerAlert();

            // You may want to add a check for the alert result here if needed
        }
    }
}