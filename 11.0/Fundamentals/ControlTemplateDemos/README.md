---
name: .NET MAUI - Control templates
description: This sample demonstrates using control templates to template custom controls and pages.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: fundamentals-controltemplates
---

# Control templates

.NET Multi-platform App UI (.NET MAUI) control templates define the visual structure of `ContentView` derived custom controls and `ContentPage` derived pages. This sample shows how a `ControlTemplate` separates the user interface (UI) of a control or page from the logic that implements it.

![The home page, TemplateBinding cards, compact template, and teal templated page on iOS and Android, in the light theme on the left and the dark theme on the right](images/controltemplates.png)

## What's in the sample

The home page groups the demos into templated controls, which use a `CardView` custom control, and templated pages:

- **TemplateBinding**: The template binds to each `CardView`'s properties with `TemplateBinding`, so every card shows its own title, colors, and avatar.
- **RelativeSource binding**: The template's root `Border` sets its `BindingContext` to the `TemplatedParent`, so ordinary bindings resolve against each `CardView`.
- **Template in a style**: An implicit `Style` sets the `ControlTemplate` of every `CardView` on the page.
- **Redefine a control's UI**: `CardViewUI` defines its own card UI in XAML, and a `ControlTemplate` replaces it with a compact row.
- **Bind to a viewmodel**: The template binds to each `CardView`, while its Delete button binds to the `PeopleViewModel`'s `DeletePersonCommand` with `RelativeSource AncestorType`.
- **ContentPresenter**: A `HeaderFooterPage` template draws a header and footer, and the page's content appears where the template places its `ContentPresenter`.
- **Change template at runtime**: A button in the footer swaps templates, and `OnApplyTemplate` gets the footer label with `GetTemplateChild`.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `ControlTemplateDemos.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build ControlTemplateDemos/ControlTemplateDemos.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The avatars are 3D [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License), bundled in `Resources/Images/Emoji` with their license file.

## Learn more

- [.NET MAUI control templates](https://learn.microsoft.com/dotnet/maui/fundamentals/controltemplate)
