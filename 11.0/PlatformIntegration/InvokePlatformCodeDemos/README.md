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

Both approaches implement a `DeviceOrientationService` that returns the device orientation. The page shows the result of each one when it appears. The services are implemented for Android and iOS, and return `Undefined` on Mac Catalyst and Windows. The app supports light and dark themes.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/invokeplatformcode-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/invokeplatformcode-light.png">
  <img alt="The orientation results on iOS and Android" src="images/invokeplatformcode-light.png">
</picture>

The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `InvokePlatformCodeDemos/Resources/Fonts`.

For more information about the sample see [Invoke platform code](https://docs.microsoft.com/dotnet/maui/platform-integration/invoke-platform-code).
