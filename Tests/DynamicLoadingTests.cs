using NUnit.Framework;
using UIAutomationFramework.Pages;
using UIAutomationFramework.Fixtures;

namespace UIAutomationFramework.Tests
{
    public class DynamicLoadingTests : BaseTest
    {
        [Test]
        [Category("Regression")]
        public async Task DynamicLoading_Should_DisplayHelloWorld()
        {
            // Arrange
            var dynamicPage = new DynamicLoadingPage(Page);

            // Navigate to page
            await dynamicPage.Navigate();

            // Act
            await dynamicPage.ClickStart();

            string result = await dynamicPage.GetResultText();

            // Assert
            Assert.That(result, Is.EqualTo("Hello World!"));
        }
    }
}