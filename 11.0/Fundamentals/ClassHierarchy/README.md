---
name: .NET MAUI - ClassHierarchy
description: This program uses .NET reflection to display a scrollable hierarchy of the public .NET MAUI types.
page_type: sample
languages:
- csharp
products:
- dotnet-maui
urlFragment: fundamentals-classhierarchy
---

# ClassHierarchy

This sample uses .NET reflection to list the public top-level types in `Microsoft.Maui.Controls`, each indented under its base class. It's a handy reference for the .NET Multi-platform App UI (.NET MAUI) type system, and shows how to build a `StackLayout` inside a `ScrollView` from code.

![The class hierarchy at the top and further down, on iOS and Android, in the light theme on the left and the dark theme on the right](images/classhierarchy.png)

## What's in the sample

The app has one page, `ClassHierarchyPage`, written entirely in C#:

- **Reflection**: The page reads the `ExportedTypes` of the assembly that contains `View`, keeps the public types that aren't interfaces, and adds any missing base types.
- **Hierarchy**: `TypeInformation` and `ClassAndSubclasses` build a tree of types, starting from `System.Object`.
- **Layout**: Each type is a `Label` in a `StackLayout` inside a `ScrollView`, and its `Margin` indents it under its base class.
- **Highlighting**: Abstract and static classes, which you can't create, are shown in the app's primary color, with a legend and a type count in the header.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `ClassHierarchy.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build ClassHierarchy/ClassHierarchy.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.

## Learn more

- [ScrollView](https://learn.microsoft.com/dotnet/maui/user-interface/controls/scrollview)
- [StackLayout](https://learn.microsoft.com/dotnet/maui/user-interface/layouts/stacklayout)
