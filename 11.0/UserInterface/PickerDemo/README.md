# Picker dialog customization

This .NET Multi-platform App UI (.NET MAUI) sample shows how to extend the `Picker` with a custom handler. `CustomPicker` adds `DialogBackgroundColor`, `DialogTextColor`, and `SelectedTextColor` properties, and `CustomPickerHandler` applies them to the native list on each platform.

Tap the picker to choose a country and see the colored list, then switch between the light and dark themes: the colors are set with `AppThemeBinding`, so the dialog follows the theme.

![The picker dialog colors page on iOS, in the light theme on the left and the dark theme on the right](images/pickerdemo.png)

For more information about this sample, see [Picker](https://learn.microsoft.com/dotnet/maui/user-interface/controls/picker) and [Customize controls with handlers](https://learn.microsoft.com/dotnet/maui/user-interface/handlers/customize).

## How the handler works

- **Android**: colors the `AlertDialog` window, and gives each list row a `ColorStateList` so the checked item uses the selected color.
- **iOS**: colors the `UIPickerView` and uses a custom delegate to color the selected row.
- **Mac Catalyst**: finds the presented `UIAlertController` and colors its embedded `UIPickerView`.
- **Windows**: styles the `ComboBox` items through `ComboBox.Resources`.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the colors and styles, in light and dark pairs.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License), [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0), and [Fluent System Icons](https://github.com/microsoft/fluentui-system-icons) (MIT License) for the theme switch. Their license files are in `Resources/Fonts`.
