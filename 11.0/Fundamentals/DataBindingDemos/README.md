---
name: .NET MAUI - Data binding
description: This sample demonstrates different data binding techniques that are available in .NET MAUI.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: fundamentals-databinding
---

# Data binding

This .NET Multi-platform App UI (.NET MAUI) sample demonstrates the data binding techniques that are available in .NET MAUI, from basic `Binding` and `SetBinding` calls to multi-bindings, commanding, and compiled bindings.

![The home page, the better color selector, and the binding fallbacks list on iOS and Android, in the light theme on the left and the dark theme on the right](images/home.png)

## What's in the sample

A data binding links a pair of properties between two objects, at least one of which is usually a user-interface object, so that changes in one property are automatically reflected in the other property. These two objects are called the *target* and the *source*:

- The *target* is the object (and property) on which the data binding is set.
- The *source* is the object (and property) referenced by the data binding.

The home page groups the demos by topic, and you can search or filter them. Each demo page names the API it uses, then shows the demo in a card, in light and dark themes.

- **Basic bindings**: `SetBinding` and `{Binding}` with a `BindingContext` or a `Source` object, in code and XAML, and `BindingContext` inheritance.
- **Binding mode**: A reverse binding that binds the source to the target, and a color selector with `TwoWay` bindings to a view model.
- **String formatting**: `StringFormat` with .NET format strings, including formatted slider values.
- **Binding path**: Sub-properties, indexers, and collections in binding paths.
- **Value converters**: Convert an `int` to a `bool`, a `bool` to text, a color, or a style, and use a `ConverterParameter`.
- **Relative bindings**: `RelativeSource` bindings to `Self`, a `FindAncestor` view model, and a `TemplatedParent`.
- **Binding fallbacks**: `FallbackValue` and `TargetNullValue` replace missing and null values in a list of monkeys.
- **Multi-bindings**: `MultiBinding` with `StringFormat` and an `IMultiValueConverter`, in XAML and C#, plus nested multi-bindings, fallback values, and a `RelativeSource` multi-binding.
- **Commanding**: Commands that enable and disable buttons, and commands with a `CommandParameter` in a decimal keypad.
- **Compiled bindings**: `x:DataType` on a page and in a `DataTemplate`, and compiled and classic bindings mixed on one page.

![The RGB color selector, switch indicators, decimal keypad, and person entry pages, in the light theme on the left and the dark theme on the right](images/demo-pages.png)

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `DataBindingDemos.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build DataBindingDemos/DataBindingDemos.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the bindings it demonstrates:

- `Resources/Styles/Colors.xaml` defines the color tokens. Most come in `Light` and `Dark` pairs, plus a shared accent palette.
- `Resources/Styles/Styles.xaml` defines implicit styles that theme every control, and explicit styles such as `Title1`, `Lead`, and `DemoSurface` that pages opt into.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The monkey images and the question mark shown for missing images are 3D [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License), bundled in `Resources/Images/Animals` with their license file, so the sample works offline.

## Learn more

- [.NET MAUI data binding](https://learn.microsoft.com/dotnet/maui/fundamentals/data-binding/)
- [Compiled bindings](https://learn.microsoft.com/dotnet/maui/fundamentals/data-binding/compiled-bindings)
