using NUnit.Framework;
using UIAutomationFramework.Pages;
using UIAutomationFramework.Utils;
using UIAutomationFramework.Fixtures;

namespace UIAutomationFramework.Tests
{
    public class FileUploadTests : BaseTest
    {
        [Test]
        [Category("Regression")]
        public async Task UploadFileSuccessfully()
        {
            var uploadPage = new FileUploadPage(Page);

            await Page.GotoAsync(ConfigReader.BaseUrl + "/upload");

            await uploadPage.UploadFile("TestData/sample.txt");

            var uploadedFile = await Page.Locator("#uploaded-files").InnerTextAsync();

            Assert.That(uploadedFile, Does.Contain("sample.txt"));
        }
    }
}