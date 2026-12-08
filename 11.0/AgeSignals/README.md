---
name: .NET MAUI - Age signals
description: This sample shows how to request a user's age range with Google Play Age Signals, Declared Age Range, and the Windows age consent API.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: platformintegration-agesignals
---

# Age Signals

This .NET Multi-platform App UI (.NET MAUI) sample shows how to ask the platform for a user's age range with one interface and a native implementation per platform: Google Play Age Signals on Android, Declared Age Range on iOS, and the age consent API on Windows.

Tap **Verify age** to request the user's age range with a minimum age of 13. The result card shows whether the user is verified, declined, or whether age signals are unavailable (with the platform's message), plus the age range, verification method, and user status that the platform returns. The app supports light and dark themes, and the screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/agesignals-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/agesignals-light.png">
  <img alt="Age verification results on iOS and Android" src="images/agesignals-light.png">
</picture>

## Platform support

| Platform | API | Minimum version |
|----------|-----|-----------------|
| Android | [Google Play Age Signals](https://developer.android.com/google/play/age-signals/overview) (`Xamarin.Google.Android.Play.Age.Signals`) | Android 7.0 (API 24) |
| iOS | [Declared Age Range](https://developer.apple.com/documentation/declaredagerange/) | iOS 26 |
| Windows | [Age consent API](https://learn.microsoft.com/uwp/api/windows.system.user.checkuserageconsentgroupasync) | Windows 11 (build 22000) |

Mac Catalyst isn't supported because the `DeclaredAgeRange` framework isn't available for Mac Catalyst.

## What's in the sample

- `Services/IAgeSignalService.cs` is the shared contract, and `Services/AgeSignalService.Android.cs`, `.iOS.cs`, and `.Windows.cs` implement it. `AgeSignals.csproj` compiles only the file for the current target framework.
- `Models/AgeVerificationResult.cs` holds the result: success, the age range, the verification method, the user status, and an error message.
- `MainPage.xaml` and `MainPage.xaml.cs` call the service and show the result.
- `DeclaredAgeRangeWrapperBinding.iOS` binds a small Swift wrapper, because the Declared Age Range API is Swift-only and can't be called from C# directly. The prebuilt `DeclaredAgeRangeWrapper.xcframework` is included. To rebuild it, see [dalexsoto/DeclaredAgeRangeSample](https://github.com/dalexsoto/DeclaredAgeRangeSample).

## Requirements and testing

**Android**: A device or emulator with the Google Play Store, for users in regions where Play shares age signals. Google has paused live responses, so `AgeSignalService.Android.cs` uses `FakeAgeSignalsManager` and returns a verified adult. Set `UseFakeForTesting` to `false` to call the live API, or change `CreateFakeAgeSignalsManager` to try the supervised, approval pending, approval denied, and unknown scenarios.

**iOS**: A physical device with iOS 26 or later, a provisioning profile with the `com.apple.developer.declared-age-range` entitlement (see `Platforms/iOS/Entitlements.plist`), and an age set through Family Sharing. In the Simulator, the API returns an error.

**Windows**: Windows 11 with the `userAccountInformation` capability, which `Package.appxmanifest` declares. Outside regions that enforce age consent, the API returns `NotEnforced`.

## Run the sample

```bash
dotnet build AgeSignals/AgeSignals.csproj -t:Run -f net11.0-android
dotnet build AgeSignals/AgeSignals.csproj -t:Run -f net11.0-ios
dotnet build AgeSignals/AgeSignals.csproj -t:Run -f net11.0-windows10.0.22000.0
```

The iOS target and the binding project build on macOS only. On Windows, the binding project shows as unloaded, and you can still build the Android and Windows targets.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` define the light and dark color tokens and the styles the page uses.
- The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The identification card image is a 3D [Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License), bundled in `Resources/Images/Emoji` with its license file.
