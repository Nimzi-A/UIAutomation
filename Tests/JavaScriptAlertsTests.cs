using NUnit.Framework;
using PlaywrightFramework.Pages;
using PlaywrightFramework.Fixtures;

namespace PlaywrightFramework.Tests
{
    public class JavaScriptAlertsTests : BaseTest
    {
        [Test]
        public async Task AcceptJavaScriptAlert()
        {
            var alertPage = new JavaScriptAlertsPage(Page);

            await Page.GotoAsync("https://the-internet.herokuapp.com/javascript_alerts");

            Page.Dialog += async (sender, dialog) =>
            {
                await dialog.AcceptAsync();
            };

            await alertPage.TriggerAlert();

            // You may want to add a check for the alert result here if needed
        }
    }
}