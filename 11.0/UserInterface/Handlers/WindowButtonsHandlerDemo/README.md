---
name: .NET MAUI - Custom Window Buttons Handler
description: "Creating a custom handler to modify window buttons (maximize, minimize) in .NET MAUI"
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: windowbuttonshandler
---

# Custom Window Buttons Handler

This sample shows how to extend the .NET Multi-platform App UI (.NET MAUI) `Window` with `CanMinimize` and `CanMaximize` properties and map them to the native window through a custom `WindowHandler`. Turn a switch off and the window's own minimize or maximize button disappears from the title bar on Mac Catalyst, or is disabled on Windows.

![The window buttons page with its minimize and maximize switches on Mac Catalyst, in the light theme on the left and the dark theme on the right](images/windowbuttonshandlerdemo.png)

## What's in the sample

- **Window buttons page**: Minimize and maximize switches that set `CanMinimize` and `CanMaximize`. A small title bar preview and a status line mirror the current state.
- **Custom window**: `Controls/CustomWindow.cs` derives from `Window` and implements `ICustomWindow`, which adds the `CanMinimize` and `CanMaximize` properties.
- **Custom handler**: `Handlers/CustomWindowHandler.cs` derives from `WindowHandler` and extends `WindowHandler.Mapper` with mappings for the new properties. `MauiProgram.cs` registers it with `AddHandler<CustomWindow, CustomWindowHandler>`.
- **Platform code**: The extension methods in the `Extensions` folder hide the native window buttons on Mac Catalyst, and change the window style on Windows.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as Xcode on a Mac for Mac Catalyst.
1. Open `WindowButtonsHandler.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build WindowButtonsHandler/WindowButtonsHandler.csproj -t:Run -f net11.0-maccatalyst
   ```

   On Windows, use `net11.0-windows10.0.19041.0`.

## Notes

- Desktop only: the project targets Mac Catalyst, and Windows when you build on Windows.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.

## Learn more

- [.NET MAUI windows](https://learn.microsoft.com/dotnet/maui/user-interface/controls/window)
- [.NET MAUI handlers](https://learn.microsoft.com/dotnet/maui/user-interface/handlers/)
