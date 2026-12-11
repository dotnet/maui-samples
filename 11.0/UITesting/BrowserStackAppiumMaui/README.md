---
name: .NET MAUI - UI testing on BrowsterStack with Appium and NUnit
description: Sample solution that demonstrates how to run your .NET MAUI app UI tests on BrowserStack with Appium and NUnit.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: uitest-browserstack
---

# Use BrowserStack App Automate with Appium NUnit UI tests for .NET MAUI Apps

This sample shows how to add [BrowserStack App Automate](https://www.browserstack.com/docs/app-automate/appium/overview) to your existing Appium NUnit UI tests for a .NET Multi-platform App UI (.NET MAUI) app, so that they run on real iOS and Android devices. It also explains the GitHub Actions workflow that runs the tests on BrowserStack.

![The BrowserStack App Automate dashboard for a passed test session of the sample app on an iPhone 14 Pro Max](imgs/OverallDashboard.png)

It's a continuation of the sample [.NET MAUI - UI testing with Appium and NUnit](../BasicAppiumNunitSample), created as part of Gerald's blog post [Getting started with UI testing .NET MAUI apps using Appium](https://devblogs.microsoft.com/dotnet/dotnet-maui-ui-testing-appium/).

## What's in the sample

- **BasicAppiumNunitSample**: A copy of the Appium and NUnit sample. The `UITests.Android` and `UITests.iOS` projects add the `BrowserStack.TestAdapter` package and a `browserstack.yml` configuration file. For details about the projects, see its [README](BasicAppiumNunitSample/README.md).
- **GitHub Actions workflow**: [`.github/workflows/browserStackTests.yml`](.github/workflows/browserStackTests.yml) builds the .NET MAUI app and runs the UI tests on BrowserStack, for both iOS and Android.

## Requirements

- A BrowserStack account, and the [BrowserStack App Automate Appium + NUnit prerequisites](https://www.browserstack.com/docs/app-automate/appium/getting-started/c-sharp/nunit/integrate-your-tests#prerequisites).
- BrowserStack App Automate Device Cloud supports only iOS and Android devices at the moment, so that's the focus of this sample. See the [BrowserStack App Automate device list](https://www.browserstack.com/list-of-browsers-and-platforms/app_automate).

> **Note:** This copy targets .NET 11 and uses BrowserStack.TestAdapter 0.53.0 instead of 0.13.3, whose MonoMod dependency rejects .NET 11. Compiling the tests doesn't establish BrowserStack cloud compatibility; running them requires your BrowserStack account, uploaded apps, and a supported device configuration.

## BrowserStack App Automate

BrowserStack's [App Automate](https://www.browserstack.com/docs/app-automate/appium/overview) lets you test your native and hybrid apps on a variety of mobile and tablet devices. The devices you access are all real devices housed in BrowserStack's data centers.

- **Run tests on 2000+ real iOS and Android devices**: App Automate gives you instant access to 2000+ real iOS and Android devices, OS versions, and form factors in the cloud, which reduces the cost of building and managing an in-house lab. You can test your app under real-world conditions and identify issues that might not appear in emulators or simulators.
- **Run test suites on BrowserStack in minutes**: The BrowserStack SDK integrates your test suites with App Automate in minutes. Install the SDK, set up a YAML file, and trigger your tests to get started. The SDK also makes it easy to use features like parallel orchestration and local testing, with no code changes.
- **Test apps in real-world user conditions**: BrowserStack lets you test the behavior of your app on different devices under different network conditions. App Automate offers several presets, and also lets you define your own custom network conditions to check your app's behavior. You can also change the network conditions midway through the test run, just like in the real world, where the end user's network varies.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation), and create a BrowserStack account.
1. Set the `BROWSERSTACK_USERNAME` and `BROWSERSTACK_ACCESS_KEY` environment variables, or add your credentials to the `browserstack.yml` file in the test project.
1. From this folder, publish the app that `browserstack.yml` points to, then run the tests on BrowserStack. For Android:

   ```bash
   dotnet publish BasicAppiumNunitSample/MauiApp/BasicAppiumNunitSample.csproj -f net11.0-android -c Release
   dotnet test BasicAppiumNunitSample/UITests.Android/UITests.Android.csproj -c Release
   ```

   For iOS, publish with `-f net11.0-ios -c Debug -r ios-arm64 -p:BuildIpa=true`, and run `UITests.iOS`. On a Mac with Apple silicon, use the x64 .NET that the BrowserStack tool sets up, as described in [GitHub Actions workflow](#github-actions-workflow).

> **Note:** The sample's `.github/workflows/browserStackTests.yml` still uses .NET 8. Update its `DOTNETVERSION` and target frameworks to .NET 11 before you use it.

## Add BrowserStack to existing UI tests

1. **Sign up for BrowserStack**:
   - Create an account on [BrowserStack](https://www.browserstack.com/) for a free trial.
   - You can find the pricing details on the [BrowserStack subscriptions page](https://www.browserstack.com/accounts/subscriptions).

1. **Create BrowserStack credentials**:
   - Get your `BROWSERSTACK_USERNAME` and `BROWSERSTACK_ACCESS_KEY` from the BrowserStack account settings.

1. **Store the credentials as GitHub secrets**:
   - Go to your GitHub repository.
   - Navigate to `Settings` > `Secrets` > `Actions`.
   - Add two new secrets: `BROWSERSTACK_USERNAME` and `BROWSERSTACK_ACCESS_KEY`.

1. **Configure BrowserStack for Android and iOS**:

   The repository includes BrowserStack configuration files for both the Android and iOS projects. These files define the settings and capabilities required to run the tests on BrowserStack. The `browserstack.yml` file for the Android project is [`BasicAppiumNunitSample/UITests.Android/browserstack.yml`](BasicAppiumNunitSample/UITests.Android/browserstack.yml), and the one for the iOS project is [`BasicAppiumNunitSample/UITests.iOS/browserstack.yml`](BasicAppiumNunitSample/UITests.iOS/browserstack.yml).

   A few key parts of this configuration file are:

   - **userName & accessKey**: Your BrowserStack credentials. They can be hardcoded or set as environment variables.
   - **automationName**: The automation engine to use. iOS commonly uses `XCUITest`, and Android commonly uses `UIAutomator2`.
   - **appiumVersion**: The version of Appium to use.
   - **app**: The path to the iOS app (IPA) or Android app (APK) to test. For .NET MAUI apps, if the app is built as part of the DevOps pipeline, you can add the path to the publish folder here.
   - **browserstackLocal**: Set to `false` to run on the BrowserStack App Automate service, which runs the tests on the selected devices in the device cloud.

   BrowserStack also has a really great [Capability Generator tool](https://www.browserstack.com/docs/app-automate/capabilities) that walks you through generating this `browserstack.yml` file. You can copy the generated file from the tool into your repo.

   ![The BrowserStack Capability Generator, with a generated browserstack.yml file for three Android devices](imgs/BSCapabilityTool.png)

   > For more details on configuring BrowserStack for Android and iOS for Appium + NUnit tests, see the [BrowserStack documentation](https://www.browserstack.com/docs/app-automate/appium/getting-started/c-sharp/nunit/integrate-your-tests).

1. **Update the UI tests to use BrowserStack**:

   - Add the `browserstack.yml` files generated in the previous step to the respective `UITests.Android` and `UITests.iOS` folders.

     > You need a separate `browserstack.yml` file for each platform.

   - Add the [BrowserStack.TestAdapter](https://www.nuget.org/packages/BrowserStack.TestAdapter) NuGet package to the respective `UITests.Android` and `UITests.iOS` projects:

     ```xml
     <PackageReference Include="BrowserStack.TestAdapter" Version="0.53.0" />
     ```

1. **Run the BrowserStack App Automate tests**:
   - Follow the [documentation](https://www.browserstack.com/docs/app-automate/appium/getting-started/c-sharp/nunit/integrate-your-tests) provided by BrowserStack to run the tests from your local machine. You can run the tests from [Visual Studio](https://www.browserstack.com/docs/app-automate/appium/getting-started/c-sharp/nunit/integrate-your-tests#Visual_Studio) on **Windows**, or with the [BrowserStack CLI](https://www.browserstack.com/docs/app-automate/appium/getting-started/c-sharp/nunit/integrate-your-tests#CLI) on **Mac**.

1. **Run the BrowserStack App Automate tests in a GitHub Actions workflow**:
   - Set up the GitHub Actions workflow to run the BrowserStack App Automate tests as part of your CI/CD automation. For Azure DevOps Pipelines, you can find the steps in the [BrowserStack documentation](https://www.browserstack.com/docs/app-automate/appium/integrations/azure).

## GitHub Actions workflow

The GitHub Actions workflow file [`.github/workflows/browserStackTests.yml`](.github/workflows/browserStackTests.yml) runs the UI tests on BrowserStack for both the iOS and Android platforms. For details on the steps that build the .NET MAUI app for testing, read the blog post [Getting Started with DevOps and .NET MAUI](https://devblogs.microsoft.com/dotnet/devops-for-dotnet-maui/). This section focuses on the steps for the BrowserStack App Automate tasks.

### Prerequisites for GitHub Actions

> Set your BrowserStack username and access key as the GitHub secrets `BROWSERSTACK_USERNAME` and `BROWSERSTACK_ACCESS_KEY`, as described earlier.

- **Install Appium**: Installs Appium and the `XCUITest` or `UIAutomator2` driver for each platform. This is needed to build the `Tests.dll` used for running the tests.

  ```bash
  npm install -g appium

  # For Android
  appium driver install uiautomator2

  # For iOS
  appium driver install xcuitest
  ```

- **For VM runner Macs with Apple silicon only**: When you use a **Mac VM runner with Apple silicon**, you need this extra step, which installs the BrowserStack .NET tool and sets it up. For more information, see [BrowserStack CLI docs, step 3: [Only for Macs with Apple Silicon] Install dotnet x64 on MacOS](https://www.browserstack.com/docs/app-automate/appium/getting-started/c-sharp/nunit/integrate-your-tests#CLI).

  ```bash
  cd BasicAppiumNunitSample/UITests.iOS
  dotnet tool install browserstack-sdk --version 1.16.3 --create-manifest-if-needed
  dotnet browserstack-sdk setup-dotnet --dotnet-path "." --dotnet-version "11.0.100" --yes
  ```

- **Build Appium BrowserStack tests**: Builds the Appium tests for Android or iOS.

  ```bash
  # For Android
  dotnet build BasicAppiumNunitSample/UITests.Android/UITests.Android.csproj -c Release

  # For iOS
  dotnet build BasicAppiumNunitSample/UITests.iOS/UITests.iOS.csproj -c Release
  ```

- **Run Appium BrowserStack tests**: Runs the Appium tests on BrowserStack.

  ```bash
  # For Android
  dotnet test BasicAppiumNunitSample/UITests.Android/UITests.Android.csproj -c Release

  # For iOS, with the dotnet x64 set up by the BrowserStack tool
  cd BasicAppiumNunitSample/UITests.iOS
  ./dotnet test
  ```

## BrowserStack test reports and dashboard

When you run your tests on BrowserStack, it generates detailed test reports. These reports include information such as test execution logs, screenshots, and videos of the test runs. You can access these reports through the [BrowserStack dashboard](https://www.browserstack.com/users/sign_in).

### BrowserStack App Automate dashboard

The [BrowserStack App Automate dashboard](https://www.browserstack.com/docs/app-automate/appium/set-up-tests/view-test-results) provides a detailed and comprehensive overview of the test execution, as shown at the top of this page. Alternatively, if you need to integrate with your own custom dashboard, you can use the [REST API](https://www.browserstack.com/docs/app-automate/api-reference/appium/overview).

Some highlights of the App Automate test report:

- **Session video**: A recording of the test as it happens in the session. Use this recording to go to the precise point in time when an error occurred, and debug. [Watch a session video of a test run](imgs/TestRunVideo.mp4).
- **Logs tab**: Select the Text Logs, Console Logs, or Screenshots tab to view detailed logs. The logs also include Appium logs and network logs.

  ![The Appium logs of a test session in the BrowserStack App Automate dashboard](imgs/AppiumLogs.png)

## Why test on real devices

UI testing and running tests on real devices are crucial for making sure that your application behaves as expected from the user's perspective. Running tests on real devices, as opposed to emulators or simulators, helps identify issues that might only appear under real-world conditions, such as different network environments, device-specific quirks, and actual user interactions. [BrowserStack App Automate](https://www.browserstack.com/docs/app-automate/appium/overview) is a great service that makes it easy to run your existing Appium NUnit tests on their App Automate Device Cloud.

## Learn more

- [Getting started with UI testing .NET MAUI apps using Appium](https://devblogs.microsoft.com/dotnet/dotnet-maui-ui-testing-appium/)
- [Getting Started with DevOps and .NET MAUI](https://devblogs.microsoft.com/dotnet/devops-for-dotnet-maui/)
- [BrowserStack App Automate with Appium and NUnit](https://www.browserstack.com/docs/app-automate/appium/getting-started/c-sharp/nunit/integrate-your-tests)
- More .NET MAUI samples in [dotnet/maui-samples](https://github.com/dotnet/maui-samples). Let us know if anything is unclear, or what you'd like to see in future samples.
