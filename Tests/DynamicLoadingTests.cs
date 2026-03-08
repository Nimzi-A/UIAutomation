using NUnit.Framework;
using PlaywrightFramework.Pages;
using PlaywrightFramework.Fixtures;

namespace PlaywrightFramework.Tests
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