using Microsoft.Playwright;
using NUnit.Framework;
using UIAutomationFramework.Utils;
using System;
using System.IO;
using NUnit.Framework.Interfaces;

namespace UIAutomationFramework.Fixtures;

public abstract class BaseTest
{
    protected IPlaywright Playwright = null!;
    protected IBrowser Browser = null!;
    protected IBrowserContext Context = null!;
    protected IPage Page = null!;

    [SetUp]
    public async Task Setup()
    {
        Playwright = await Microsoft.Playwright.Playwright.CreateAsync();

        var options = new BrowserTypeLaunchOptions
        {
            Headless = ConfigReader.Headless,
            SlowMo = ConfigReader.SlowMo
        };

        Browser = ConfigReader.Browser.ToLower() switch
        {
            "firefox" => await Playwright.Firefox.LaunchAsync(options),
            "webkit" => await Playwright.Webkit.LaunchAsync(options),
            _ => await Playwright.Chromium.LaunchAsync(options)
        };

        Context = await Browser.NewContextAsync(new BrowserNewContextOptions
        {
            ViewportSize = new ViewportSize
            {
                Width = ConfigReader.Width,
                Height = ConfigReader.Height
            }
        });

        Page = await Context.NewPageAsync();
    }

    [TearDown]
    public async Task TearDown()
    {
        if (TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed)
        {
            try
            {
                var screenshotDir = Path.Combine(TestContext.CurrentContext.WorkDirectory, "TestResults", "Screenshots");

                Directory.CreateDirectory(screenshotDir);

                var testName = TestContext.CurrentContext.Test.Name;
                var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");

                var filePath = Path.Combine(screenshotDir, $"{testName}_{timestamp}.png");

                if (Page != null && !Page.IsClosed)
                {
                    await Page.ScreenshotAsync(new PageScreenshotOptions
                    {
                        Path = filePath,
                        FullPage = true
                    });

                    TestContext.AddTestAttachment(filePath);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Screenshot capture failed: {ex.Message}");
            }
        }

        if (Page != null)
            await Page.CloseAsync();

        if (Context != null)
            await Context.CloseAsync();

        if (Browser != null)
            await Browser.CloseAsync();

        Playwright?.Dispose();
    }
}