---
name: .NET MAUI - Customize a handler
description: This sample demonstrates how to customize a .NET MAUI handler.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: userinterface-customizehandler
---

# Customize a handler

.NET Multi-platform App UI (.NET MAUI) handlers map cross-platform controls to native views on each platform. This sample shows how to customize a handler, such as `EntryHandler`, to change the native view behind a control.

![The home page and demo pages on iOS, in the light theme on the left and the dark theme on the right](images/customizehandlersdemo.png)

## What's in the sample

Each demo makes an `Entry` select all of its text when it gets focus:

- **Customize every Entry**: `EntryHandler.Mapper.AppendToMapping` changes the native view for every `Entry`, with conditional compilation for each platform.
- **Customize one Entry**: The same mapper customization, limited to a `MyEntry` subclass.
- **Handler lifecycle**: The `HandlerChanged` and `HandlerChanging` events, with conditional compilation.
- **Partial methods**: Platform code in partial methods, in partial classes under the *Platforms* folders.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `CustomizeHandlersDemo.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build CustomizeHandlersDemo/CustomizeHandlersDemo.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.

## Learn more

- [Customize .NET MAUI controls with handlers](https://learn.microsoft.com/dotnet/maui/user-interface/handlers/customize)
- [Handlers](https://learn.microsoft.com/dotnet/maui/user-interface/handlers/)
