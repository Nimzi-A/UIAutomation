# Playwright .NET UI Automation Framework

This repository contains a sample **UI automation framework** built using **Playwright .NET and NUnit**.

The goal of this project is to demonstrate how a modern QA automation framework can be structured using **Page Object Model (POM)**, **config-driven browser setup**, and **clean test architecture**, integrated with **CI/CD using GitHub Actions**.

---

## Tech Stack

- C#
- Playwright .NET
- NUnit
- FluentAssertions
- Page Object Model (POM)
- Configuration via `appsettings.json`
- GitHub Actions CI/CD

---

## Project Structure

```
UIAutomationFramework
│
├── Fixtures
│   └── BaseTest.cs → Browser setup and teardown
│
├── Pages
│   └── Page Object classes
│
├── Tests
│   └── UI test cases
│
├── TestData
│   └── Test files (e.g. upload files)
│
├── Utils
│   └── Utility classes (e.g. ConfigReader)
│
├── .github
│   └── workflows
│       ├── smoke-tests.yml
│       └── nightly-regression.yml
│
├── appsettings.json → Test configuration
├── README.md
└── UIAutomationFramework.csproj
```

---

## Configuration

Browser configuration is managed through **appsettings.json**.

Example:

```json
{
  "Browser": {
    "Name": "chromium",
    "Headless": false,
    "SlowMo": 100,
    "Width": 1366,
    "Height": 768
  },
  "TestSettings": {
    "BaseUrl": "https://the-internet.herokuapp.com"
  }
}
```

This allows browser settings to be changed **without modifying test code**.

---

## Running the Tests

### Restore dependencies

```
dotnet restore
```

### Build the project

```
dotnet build
```

### Install Playwright browsers

```
pwsh bin/Debug/net8.0/playwright.ps1 install
```

### Run tests

```
dotnet test
```

---

## Example UI Test

```csharp
[Test]
[Category("Smoke")]
public async Task Valid_Login_Should_Succeed()
{
    var loginPage = new LoginPage(Page);

    await loginPage.NavigateAsync();
    await loginPage.LoginAndWaitForMessageAsync("tomsmith", "SuperSecretPassword!");
    var messageText = await loginPage.GetFlashMessageAsync();

    messageText.Should().Contain("You logged into a secure area");
}
```

---

## CI/CD

This project includes **GitHub Actions CI pipelines**.

### Smoke Tests
- Run automatically on **every push and pull request**
- Execute critical UI tests

### Regression Tests
- Run **nightly**
- Execute the full UI regression suite

The pipeline performs:

- Code checkout
- .NET setup
- Dependency restore
- Project build
- Playwright browser installation
- Automated test execution

---

## Purpose of This Project

This project demonstrates:

- Building a **maintainable UI automation framework**
- Implementing **Page Object Model**
- Managing **test configuration via JSON**
- Structuring automation code for scalability
- Running automated tests using **CI/CD pipelines**

---
