---
name: .NET MAUI - RadioButton
description: This sample demonstrates how to use the .NET MAUI RadioButton.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: userinterface-radiobutton
---

# RadioButton

The .NET Multi-platform App UI (.NET MAUI) `RadioButton` is a type of button that lets users select one option from a set. Each option is one radio button, and you can select only one radio button in a group. This sample shows text and image content, grouping in XAML and code, binding the selected value, visual states, and a control template.

![The home page, text and image content, and control template demos, in the light theme on the left and the dark theme on the right](images/home.png)

## What's in the sample

The home page lists the demos by category. Each demo page names the API it uses, then shows the radio buttons in a card with the choice you made, in light and dark themes. By default, each `RadioButton` displays text.

- **Text and images**: `Content` sets what a `RadioButton` displays: a string, or a `View` such as an `Image`. `Value` identifies the option when `Content` isn't text, and `CheckedChanged` reports each choice.
- **Content on each platform**: A string `Content` works everywhere. A `View` as `Content` needs a `ControlTemplate` on Android, while iOS, Mac Catalyst, and Windows display it directly.
- **Groups in XAML**: Radio buttons that share a `GroupName` are mutually exclusive. Set `GroupName` on each `RadioButton`, or set `RadioButtonGroup.GroupName` once on their layout.
- **Groups in code**: The same groups, built in C# with `GroupName` and `RadioButtonGroup.SetGroupName`.
- **Bind the selection**: `RadioButtonGroup.GroupName` and `RadioButtonGroup.SelectedValue` are bound to a view model, so checking a `RadioButton` sets the selection to its `Value` with no event handlers.
- **Visual states**: A `Style` sets `TextColor` and `Opacity` in the `Checked` and `Unchecked` visual states.
- **Control template**: A `ControlTemplate` replaces the visual structure of the `RadioButton` on every platform. Its `Checked` and `Unchecked` visual states highlight the tile, and a `ContentPresenter` shows each image and label.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `RadioButtonDemos.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build RadioButtonDemos/RadioButtonDemos.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the radio buttons it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette. It also defines the brushes that the default `RadioButton` control template uses for its circle on iOS and Mac Catalyst.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control, and explicit styles such as `Title1`, `Lead`, `DemoSurface`, and `Result` that pages opt into. The visual states and control template demos base their page styles on the keyed `DefaultRadioButton` style.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The animal images are 3D [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License), bundled in `Resources/Images/Animals` with their license file.

## Learn more

- [RadioButton](https://learn.microsoft.com/dotnet/maui/user-interface/controls/radiobutton)
