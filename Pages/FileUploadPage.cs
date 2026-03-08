using Microsoft.Playwright;

namespace UIAutomationFramework.Pages
{
    public class FileUploadPage : BasePage
    {
        private readonly ILocator fileInput;
        private readonly ILocator uploadButton;

        public FileUploadPage(IPage page) : base(page)
        {
            fileInput = page.Locator("#file-upload");
            uploadButton = page.Locator("#file-submit");
        }

        public async Task UploadFile(string path)
        {
            await fileInput.SetInputFilesAsync(path);
            await uploadButton.ClickAsync();
        }
    }
}