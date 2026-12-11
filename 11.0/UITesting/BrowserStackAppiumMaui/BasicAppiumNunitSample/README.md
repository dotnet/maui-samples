# .NET MAUI UI testing with Appium and NUnit

This sample is a bare-bones project structure that shows how to get started with UI tests for a .NET Multi-platform App UI (.NET MAUI) app, using Appium and NUnit. This copy is part of the [BrowserStack App Automate sample](../README.md), which runs the same tests on BrowserStack's device cloud.

The tests use [NUnit](https://nunit.org/) as the test framework and run through Appium. The Android and iOS test projects use version 5.0.0 of the Appium v5 NuGet package, `Appium.WebDriver`, and the macOS and Windows test projects use its release candidate. During development, the release candidate proved very stable, and the code has become significantly cleaner.

## What's in the sample

The solution, `BasicAppiumNunitSample.sln`, contains these projects:

- **MauiApp**: `BasicAppiumNunitSample.csproj`, a File > New .NET MAUI project, as you'd create it from Visual Studio or the command line. The only change is that the `Button` in `MainPage.xaml` has an `AutomationId` attribute, `CounterBtn`. The UI tests use this identifier to find the button.
- **UITests.Shared**: Code that's shared across all the platforms, and tests that run on all of them. For example, the tests in `MainPageTests.cs` are platform agnostic and run on Android, iOS, macOS, and Windows. `AppiumServerHelper.cs` starts and stops the Appium server as part of the test run.
- **UITests.Android**: Code that bootstraps the UI tests on Android, and Android-specific tests. It also contains the `browserstack.yml` file that configures BrowserStack App Automate.
- **UITests.iOS**: Code that bootstraps the UI tests on iOS, and iOS-specific tests. It also contains the `browserstack.yml` file that configures BrowserStack App Automate.
- **UITests.macOS**: Code that bootstraps the UI tests on macOS, and macOS-specific tests.
- **UITests.Windows**: Code that bootstraps the UI tests on Windows, and Windows-specific tests.

If you don't need a platform, you can safely remove its platform-specific project.

Each platform-specific project contains an `AppiumSetup.cs` file. This file contains the details for each platform and configures the values accordingly. Each class contains inline comments that describe the values.

> [!IMPORTANT]
> You must change the unique app identifier to your own. This can be either the path to the app executable or the app's unique identifier, for example `com.mycompany.myapp`.

### Code share considerations

While .NET MAUI uses the single-project approach by default, that isn't always what you want for UI testing. Therefore, there's a project for each platform you want to target. However, the tests run most smoothly if they're bundled into one assembly.

To make this possible, `UITests.Shared` is a so-called [NoTargets project](https://github.com/microsoft/MSBuildSdks/blob/main/src/NoTargets/). This type of project produces no assembly of its own. Instead, it acts as a collection of files that are easily accessible from within Visual Studio, where you can add, remove, and edit them.

Each platform-specific project has invisible links to the files of the shared project, and compiles them together with the platform-specific tests. There's no project reference between the shared project and the platform projects. The `.csproj` file of each platform project creates the links. This way, all the code ends up in one assembly, which makes it easier to run the UI tests.

Typically, you won't notice any of this or have to worry about it.

## Prerequisites

Tests are executed through [Appium](https://appium.io/). Appium works by having a server execute the tests on a client application that runs on the target device, so running the tests requires an Appium server. This sample includes code that automatically starts and stops the Appium server as part of the test run. However, you still need to install Appium and its prerequisites on the machine that you want to run the tests on:

- [Node.js](https://nodejs.org/): needed to run Appium.
- Appium version 2.0 or later.
- Appium drivers:
  - UIAutomator2 for testing your Android app. You can use it on both macOS and Windows.
  - XCUITest for testing your iOS app. It's only available on macOS.
  - Mac2 for testing your macOS app. It's only available on macOS.
    - For macOS, you also need [Carthage](https://github.com/Carthage/Carthage).
  - Windows for testing your Windows app. It's only available on Windows.
- For Windows, install [WinAppDriver](https://github.com/microsoft/WinAppDriver). Make sure to use version 1.2.1. Other versions might not work.

## Writing tests

Ideally, the majority of your tests are in the `UITests.Shared` project. The goal of .NET MAUI is to write your code once and deploy it to all the different platforms. As a result, the tests should also be able to run from a single codebase and still test your app on all targeted platforms.

However, there might be scenarios where you need platform-specific tests. Put these in the respective platform project.

This solution uses the NUnit framework, so your tests can use all the features that NUnit has to offer. For example, consider `MainPageTests.cs` in `UITests.Shared`:

```csharp
public class MainPageTests : BaseTest
{
    [Test]
    public void AppLaunches()
    {
        App.GetScreenshot().SaveAsFile($"{nameof(AppLaunches)}.png");
    }

    [Test]
    public void ClickCounterTest()
    {
        // Arrange
        // Find elements with the value of the AutomationId property
        var element = FindUIElement("CounterBtn");

        // Act
        element.Click();
        Task.Delay(500).Wait(); // Wait for the click to register and show up on the screenshot

        // Assert
        App.GetScreenshot().SaveAsFile($"{nameof(ClickCounterTest)}.png");
        Assert.That(element.Text, Is.EqualTo("Clicked 1 time"));
    }
}
```

This class inherits from `BaseTest`. This base class contains the `App` property, which you use to interact with your app. For example, the test calls its `GetScreenshot` method to capture a screenshot of your app while the test runs. This is purposely similar to how Xamarin.UITest interacts with the app under test.

You can also use `App` to find user interface elements. There are multiple ways to identify an element, but where possible, add the `AutomationId` property to your .NET MAUI element and identify the element through it in your test. The `BaseTest` class also includes a `FindUIElement` helper method. Because Windows identifies UI elements differently, this helper method unifies the API so that tests run on all platforms. Under the hood, it calls `App.FindElement(MobileBy.Id(id))`, or `App.FindElement(MobileBy.AccessibilityId(id))` on Windows, where `id` is the value of `AutomationId` in your .NET MAUI app.

Each method has a `[Test]` attribute, which marks it as a test that can be discovered and run. Inside the test methods, you write your test code. Use the `App` object to interact with your .NET MAUI app, and use NUnit assertions to verify the outcome.

## Run the sample

For Android and iOS, follow the parent sample's [Run the sample](../README.md#run-the-sample) instructions to configure BrowserStack credentials, publish the app, and run the cloud tests. This copy's Android and iOS projects include the BrowserStack adapter; deploying a Debug app locally does not create the published app that their configuration requires.

### Local testing

For local testing, use the [standalone Appium and NUnit sample](../../BasicAppiumNunitSample/README.md), which does not include the BrowserStack adapter. The following steps and notes describe local testing; run these commands from that standalone sample's folder.

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Install Appium and the drivers you need, as described in [Prerequisites](#prerequisites).
1. Open `BasicAppiumNunitSample.sln` in Visual Studio or Visual Studio Code, or deploy the app from the sample folder:

   ```bash
   dotnet build MauiApp/BasicAppiumNunitSample.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.
1. Run the tests from the Visual Studio Test Explorer, or run `dotnet test` from the command line, for example:

   ```bash
   dotnet test UITests.Android/UITests.Android.csproj
   ```

To run the tests, an Appium server must be available and running, and it must be able to reach the emulators, simulators, or physical devices as needed. For Android, either specify the emulator to use in the configuration, or have an emulator running or a device connected. If no emulator or device is detected, the tests don't run, and they throw an exception that says no connected Android device could be found.

> [!NOTE]
> For all platforms apart from macOS, you typically want to have your app deployed on the device that you want to test on. Make sure the latest version of your app is deployed to your device. The tests run against that app. The way this sample is set up, it does **not** deploy the app for you as part of the test run.

This sample automatically starts and stops the Appium server for you as part of the test run. This assumes that all of the prerequisites are installed correctly.

If you want to start the Appium server manually, go into the `AppiumSetup.cs` file in each of the platform projects and comment out the lines that call `AppiumServerHelper`. There are two: one to start the server and one to stop it.

Then make sure the Appium server is started before you run the tests, and optionally configure the Appium drivers in code so that they can reach your own server.

### Android Debug vs Release builds

Android has the concept of [Fast Deployment](https://learn.microsoft.com/xamarin/android/deploy-test/building-apps/build-process#fast-deployment), which needs some special configuration when you run with Appium.

The `AppiumSetup.cs` file in the `UITests.Android` project has inline comments with instructions. However, this part of the configuration depends heavily on how you set up your testing. If you use a Debug configuration build, everything is set up as it should be. When you want to test your resulting APK or AAB file, or the Release configuration build, comment out the Debug configuration code, uncomment the Release configuration code, and make sure the path to your app binary is correct.

## Learn more

- [Getting started with UI testing .NET MAUI apps using Appium](https://devblogs.microsoft.com/dotnet/dotnet-maui-ui-testing-appium/)
- [Use BrowserStack App Automate with Appium NUnit UI tests](../README.md)
- [`Element.AutomationId`](https://learn.microsoft.com/dotnet/api/microsoft.maui.controls.element.automationid)
- [Appium documentation](https://appium.io/docs/en/latest/)
