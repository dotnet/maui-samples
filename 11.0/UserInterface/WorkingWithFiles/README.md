---
name: .NET MAUI - Working with Files
description: "How to use System.IO to work with files in .NET MAUI"
page_type: sample
languages:
- csharp
products:
- dotnet-maui
urlFragment: workingwithfiles
---

# Working with Files

This sample shows how to work with files in .NET Multi-platform App UI (.NET MAUI) using `System.IO`. You learn how to read files that are built into the app as embedded resources, and how to save and load a file in the app's data directory.

![The home page and demo pages on iOS, in the light theme on the left and the dark theme on the right](images/workingwithfiles.png)

## What's in the sample

- **Text file**: Reads a text file that's built into the app as an embedded resource, with `GetManifestResourceStream`.
- **XML file**: Turns an embedded XML file into a list of monkeys with `XmlSerializer`.
- **JSON file**: Turns an embedded JSON file into a list of earthquakes with `System.Text.Json`.
- **Save and load**: Saves text to a file in `FileSystem.AppDataDirectory` and loads it back.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `WorkingWithFiles.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build WorkingWithFiles/WorkingWithFiles.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The monkey image is a 3D [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License). Its license file is in `Resources/Images/Emoji`.

## Learn more

- [File system helpers](https://learn.microsoft.com/dotnet/maui/platform-integration/storage/file-system-helpers)
