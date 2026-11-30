---
name: .NET MAUI - HybridWebView
description: This sample demonstrates how to use a .NET MAUI HybridWebView to host HTML/JS/CSS content, and communicate between that content and .NET.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: userinterface-hybridwebview
---

# HybridWebView

The .NET Multi-platform App UI (.NET MAUI) `HybridWebView` hosts HTML, JavaScript, and CSS content from your app package in a web view, and lets the web content and your C# code talk to each other. The whole app, including the web content, runs locally on the device.

In this sample, native buttons send a raw message to the web page with `SendRawMessage` and call JavaScript functions with `InvokeJavaScriptAsync`. Buttons in the web page send raw messages to C# and call synchronous and asynchronous C# methods with `window.HybridWebView.InvokeDotNet`, and both sides log what they receive. The page also opens a bundled PDF and shows an image that a `WebResourceRequested` handler supplies from C#. The web content follows the app's light or dark theme, and the screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/hybridwebviewdemo-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/hybridwebviewdemo-light.png">
  <img alt="The HybridWebView page with native buttons and the hosted web content on iOS and Android" src="images/hybridwebviewdemo-light.png">
</picture>

For more information about this sample, see [.NET MAUI HybridWebView](https://learn.microsoft.com/dotnet/maui/user-interface/controls/hybridwebview).

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs. The web content in `Resources/Raw/wwwroot/styles/app.css` uses the same palette.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
