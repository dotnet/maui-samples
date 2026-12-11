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

The .NET Multi-platform App UI (.NET MAUI) `HybridWebView` hosts HTML, JavaScript, and CSS content from your app package in a web view, and lets the web content and your C# code talk to each other. In this sample, the whole app, including the web content, runs locally on the device.

![The HybridWebView page with native buttons and the hosted web content on iOS, in the light theme on the left and the dark theme on the right](images/hybridwebviewdemo.png)

## What's in the sample

- **C# to JavaScript**: Native buttons send a raw message to the web page with `SendRawMessage`, and call synchronous and asynchronous JavaScript functions with `InvokeJavaScriptAsync`.
- **JavaScript to C#**: Buttons in the web page send raw messages to C#, which handles them in the `RawMessageReceived` event, and call synchronous and asynchronous C# methods with `window.HybridWebView.InvokeDotNet`. `SetInvokeJavaScriptTarget` makes the methods of `MainPage` callable from JavaScript. Both sides log what they receive.
- **Web content**: The page in `Resources/Raw/wwwroot` opens a bundled PDF, and shows an image that a `WebResourceRequested` handler supplies from C#.
- **Theming**: The web content follows the app's light or dark theme.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `HybridWebViewDemo.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build HybridWebViewDemo/HybridWebViewDemo.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs. The web content in `Resources/Raw/wwwroot/styles/app.css` uses the same palette.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.

## Learn more

- [HybridWebView](https://learn.microsoft.com/dotnet/maui/user-interface/controls/hybridwebview)
