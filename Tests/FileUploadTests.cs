using NUnit.Framework;
using PlaywrightFramework.Pages;
using PlaywrightFramework.Fixtures;

namespace PlaywrightFramework.Tests
{
    public class FileUploadTests : BaseTest
    {
        [Test]
        public async Task UploadFileSuccessfully()
        {
            var uploadPage = new FileUploadPage(Page);

            await Page.GotoAsync("https://the-internet.herokuapp.com/upload");

            await uploadPage.UploadFile("TestData/sample.txt");

            var uploadedFile = await Page.Locator("#uploaded-files").InnerTextAsync();

            Assert.That(uploadedFile, Does.Contain("sample.txt"));
        }
    }
}