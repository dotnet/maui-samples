---
name: .NET MAUI - Invoke platform code
description: This sample demonstrates how to invoke platform code in a .NET MAUI app.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: platformintegration-invokeplatformcode
---

# Invoke platform code

This sample demonstrates two different approaches to invoking platform code in a .NET Multi-platform App UI (.NET MAUI) app. The first uses conditional compilation to target different platforms, and the second uses partial methods.

![The orientation results on iOS and Android, in the light theme on the left and the dark theme on the right](images/invokeplatformcode.png)

## What's in the sample

Both approaches implement a `DeviceOrientationService` that returns the device orientation. The page shows the result of each one when it appears. The app supports light and dark themes.

- **Conditional compilation**: `Services/ConditionalCompilation/DeviceOrientationService.cs` is one class with `#if ANDROID` and `#if IOS` blocks that call each platform's API.
- **Partial methods**: `Services/PartialMethods/DeviceOrientationService.cs` declares a partial `GetOrientation` method, and each `Platforms` folder implements it in its own `DeviceOrientationService.cs`.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `InvokePlatformCodeDemos.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build InvokePlatformCodeDemos/InvokePlatformCodeDemos.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Notes

- The services are implemented for Android and iOS, and return `Undefined` on Mac Catalyst and Windows.

## Styling and assets

The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `InvokePlatformCodeDemos/Resources/Fonts`.

## Learn more

- [Invoke platform code](https://learn.microsoft.com/dotnet/maui/platform-integration/invoke-platform-code)
- [Configure multi-targeting](https://learn.microsoft.com/dotnet/maui/platform-integration/configure-multi-targeting)
