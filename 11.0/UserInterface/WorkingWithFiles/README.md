---
name: .NET MAUI - Working with Files
description: "How to use System.IO to work with files in .NET MAUI"
page_type: sample
languages:
- csharp
products:
- maui
urlFragment: workingwithfiles
---

# Working with Files

This sample shows how to work with files in .NET MAUI using `System.IO`. It reads text, XML, and JSON files that are built into the app as embedded resources, and turns the XML and JSON into lists of monkeys and earthquakes with `XmlSerializer` and `System.Text.Json`. It also saves text to a file in `FileSystem.AppDataDirectory` and loads it back. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/workingwithfiles-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/workingwithfiles-light.png">
  <img alt="The home page and demo pages on iOS and Android" src="images/workingwithfiles-light.png">
</picture>

For more information about this sample, see [File system helpers](https://learn.microsoft.com/dotnet/maui/platform-integration/storage/file-system-helpers).

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The monkey image is a 3D [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License). Its license file is in `Resources/Images/Emoji`.
