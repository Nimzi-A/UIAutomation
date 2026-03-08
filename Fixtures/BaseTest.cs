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

    private string ScreenshotDir = null!;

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

        // Create artifact directory inside project
        var projectDir = Directory.GetParent(Directory.GetCurrentDirectory())!.Parent!.Parent!.FullName;

        ScreenshotDir = Path.Combine(projectDir, "Artifacts", "Screenshots");

        Directory.CreateDirectory(ScreenshotDir);
    }

    [TearDown]
    public async Task TearDown()
    {
        if (TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed)
        {
            try
            {
                var testName = TestContext.CurrentContext.Test.MethodName;
                var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");

                var filePath = Path.Combine(ScreenshotDir, $"{testName}_{timestamp}.png");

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