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

This sample uses .NET reflection to list the public top-level types in `Microsoft.Maui.Controls`, each indented under its base class. Abstract and static classes, which you can't create, are highlighted.

ClassHierarchy is a handy reference for the .NET Multi-platform App UI (.NET MAUI) type system, and shows how to build a `StackLayout` inside a `ScrollView` from code.

![The class hierarchy at the top and further down, on iOS and Android, in the light theme on the left and the dark theme on the right](images/classhierarchy.png)

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
