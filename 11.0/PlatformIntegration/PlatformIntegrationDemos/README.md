---
name: .NET MAUI - Platform integration
description: This sample demonstrates how to use cross-platform APIs for common device features.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: platformintegration-essentials
---

# Platform integration

This .NET Multi-platform App UI (.NET MAUI) sample shows the cross-platform APIs that give you access to platform features from C#, such as sensors, device information, network connectivity, secure storage, and browser-based authentication. Each API has its own demo page, grouped by category, which you can search or filter on the home page.

![The home page on iOS and Android, in the light theme on the left and the dark theme on the right](images/home.png)

## What's in the sample

Each demo page names the API it uses, then shows a card with the controls and the results. The home page groups the pages into eight categories:

- **App model**: App Info (`AppInfo`), Browser (`Browser`), Launcher (`Launcher`), Permissions (`Permissions`), and Semantic Screen Reader (`SemanticScreenReader`).
- **Communication**: Contacts (`Contacts`), Email (`Email`), Phone Dialer (`PhoneDialer`), SMS (`Sms`), Connectivity (`Connectivity`), and Web Authenticator (`WebAuthenticator` and `AppleSignInAuthenticator`).
- **Sharing**: Clipboard (`Clipboard`) and Share (`Share`) for text, links, and files.
- **Device**: Battery (`Battery`), Device Info (`DeviceInfo` and `DeviceDisplay`), Flashlight (`Flashlight`), Haptic Feedback (`HapticFeedback`), Keep Screen On (`DeviceDisplay.KeepScreenOn`), and Vibration (`Vibration`).
- **Location**: Geocoding (`Geocoding`), Geolocation (`Geolocation`), and Maps (`Map`).
- **Sensors**: Accelerometer, including shake detection, Barometer, Compass, Gyroscope, Magnetometer, and Orientation Sensor, plus an All Sensors page that runs them all at once.
- **Media**: Media Picker (`MediaPicker`), Screenshot (`Screenshot`), Text to Speech (`TextToSpeech`), Unit Converters (`UnitConverters`), and Color Converters (`Color` methods such as `WithHue` and `GetComplementary`).
- **Storage**: File Picker (`FilePicker`), File System (`FileSystem`), Preferences (`Preferences`), and Secure Storage (`SecureStorage`).

The home page also uses `VersionTracking` to welcome you on first launch, and the sensor and contacts pages update the UI with `MainThread`. The app registers App Info and Battery Info app actions, the shortcuts on the app icon, with `AddAppAction` and `OnAppAction`.

![The Accelerometer, Geolocation, Color Converters, and Permissions pages, in the light theme on the left and the dark theme on the right](images/api-pages.png)

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. Open `PlatformIntegrationDemo.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder:

   ```bash
   dotnet build PlatformIntegrationDemo/PlatformIntegrationDemo.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Notes

Some APIs need real hardware or services. In a simulator or emulator, sensors report zeros, the flashlight and vibration aren't available, and the phone dialer, SMS, and email apps might be missing.

## Styling and assets

All styling lives in resource dictionaries, so each page contains little more than the API it demonstrates:

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the color tokens and styles shared with the other gallery samples, such as `Title1`, `Lead`, and `DemoSurface`.
- `Resources/Styles/DemoStyles.xaml` adds the styles specific to this sample, such as the API chip and the sensor readouts.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.

## Learn more

- [Platform integration](https://learn.microsoft.com/dotnet/maui/platform-integration/)
