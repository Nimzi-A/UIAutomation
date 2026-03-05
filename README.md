# Playwright .NET UI Automation Framework

This repository contains a sample **UI and API automation framework** built using **Playwright .NET and NUnit**.

The goal of this project is to demonstrate how a modern QA automation framework can be structured using **Page Object Model (POM)**, **config-driven browser setup**, and **clean test architecture**.

---

## Tech Stack

- C#
- Playwright .NET
- NUnit
- FluentAssertions
- Page Object Model (POM)
- Configuration via appsettings.json

---

## Project Structure

PlaywrightFramework  
├── Tests → UI test cases  
├── Pages → Page Object classes  
├── Fixtures → BaseTest (browser setup and teardown)  
├── Api → Example API tests  
├── Models → Data models  
├── Utils → Utilities such as ConfigReader  
├── appsettings.json → Test configuration  
└── PlaywrightFramework.csproj

---

## Configuration

Browser configuration is managed through **appsettings.json**.

Example:

{
  "Browser": {
    "Name": "chromium",
    "Headless": false,
    "SlowMo": 100,
    "Width": 1366,
    "Height": 768
  },
  "TestSettings": {
    "BaseUrl": "https://www.google.com"
  }
}

This allows the framework to switch browser settings without modifying test code.

---

## Running the Tests

### Install dependencies

dotnet restore

### Install Playwright browsers

dotnet build  
pwsh bin/Debug/net8.0/playwright.ps1 install

### Run tests

dotnet test

---

## Example UI Test

```csharp
[Test]
public async Task Search_Should_Show_Results()
{
    var google = new GooglePage(Page);

    await google.GoToAsync();
    await google.SearchAsync("Playwright .NET");

    Page.Url.Should().Contain("search");
}