---
name: .NET MAUI - Live Activity
description: "A .NET MAUI sample demonstrating an iOS Live Activity implemented with a Swift bridge (ActivityKit) and a WidgetKit extension."
page_type: sample
languages:
- csharp
products:
- dotnet-maui
urlFragment: platformintegration-live-activity
---

# Live Activity

This .NET Multi-platform App UI (.NET MAUI) sample (`LiveActivityDemo`) shows how to start, update, and end an iOS **Live Activity**. Because **ActivityKit** and **WidgetKit** are Swift-only, it integrates native Swift code through a Swift bridge and a widget extension that you build with Xcode.

![The Live Activity page on iOS after an update, and on Android, in the light theme on the left and the dark theme on the right](images/liveactivity.png)

## What's in the sample

- **Live Activity page**: `MainPage.xaml` lists the steps to try, shows the status of the Live Activity, and has **Start**, **Update (+10%)**, and **End** buttons. It supports light and dark themes.
- **Swift bridge**: A small Swift bridge compiled as an **XCFramework** exposes a P/Invoke surface for C#: the `LA_Start`, `LA_Update`, and `LA_End` functions.
- **Widget extension**: A **Widget Extension (.appex)** implemented in SwiftUI renders the Live Activity and Dynamic Island UI.

The sample includes prebuilt copies of the Swift bridge (`Platforms/iOS/LiveActivityBridge.xcframework`) and a Release build of the widget extension for the iOS simulator (`Platforms/iOS/PlugIns/iphonesimulator/`), so you can run it in the simulator without opening Xcode or rebuilding the Swift artifacts. You still need Xcode installed, because the .NET MAUI iOS build uses its SDK and tools.

To run the sample on a device, build the widget extension for devices and sign it with your own team, as described in [Build the Widget](#build-the-widget). A device extension must be signed, and the .NET build doesn't sign it for you, so the sample doesn't include one. Without it, the app still runs on a device, but no Live Activity appears.

The rest of this section, and the setup sections that follow, explain the Xcode workflow that produced the native artifacts used in this sample.

### Folder and component overview

From inside `11.0/PlatformIntegration/LiveActivityDemo/` you will find:

```text
LiveActivityDemo/                # .NET MAUI project root
  LiveActivityDemo.csproj        # Includes conditional bundling of PlugIns for simulator/device
  App.xaml / MainPage.xaml       # UI with Start / Update / End buttons
  Platforms/iOS/
    Info.plist                   # Has NSSupportsLiveActivities keys
    LiveActivityBridge.xcframework/   # Built Swift bridge framework (already universal for sim/device)
    PlugIns/                     # Drop your built widget .appex here
      (iphonesimulator/)*        # Optional subfolder if you separate simulator appex
  Resources/                     # Fonts, images, splash, styles
native/
  LiveActivityBridge/            # Swift Package (sources for bridge that becomes the XCFramework)
    Package.swift
    Sources/LiveActivityBridge/
  LiveActivityAppHost/           # Xcode project: optional SwiftUI host app (not required by MAUI build)
    LiveActivityWidget/          # Swift sources for the Widget Extension UI (LiveActivityWidgetExtension target)
```

Key ideas:

- The **MAUI app** owns runtime logic and calls exported C functions (`LA_Start`, `LA_Update`, `LA_End`) defined in the Swift bridge.
- The **Swift bridge** isolates ActivityKit usage and exposes only C-compatible entry points.
- The **Widget Extension** (WidgetKit) uses the same attributes and state model to render Lock Screen and Dynamic Island content.
- The **.appex** bundle must end up at `LiveActivityDemo.app/PlugIns/<YourWidget>.appex` inside the final iOS app bundle.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and Xcode on a Mac for iOS.
1. The prebuilt Swift bridge and widget extension are already in `Platforms/iOS`, so you don't need Xcode setup to run the sample. To change them, see [One-time manual setup in Xcode](#one-time-manual-setup-in-xcode).
1. Open `LiveActivityDemo.sln` in Visual Studio or Visual Studio Code, or run the app from the sample folder with the iOS target framework and the runtime for your simulator or device:

   ```bash
   dotnet build LiveActivityDemo/LiveActivityDemo.csproj -t:Run -f net11.0-ios -r iossimulator-arm64  # Simulator
   dotnet build LiveActivityDemo/LiveActivityDemo.csproj -t:Run -f net11.0-ios -r ios-arm64           # Device (adjust runtime if needed)
   ```

   The app also builds for `net11.0-android`, `net11.0-maccatalyst`, and `net11.0-windows10.0.19041.0`, where the buttons only report "iOS only".

Buttons on the main page:

- **Start**: Creates a new Live Activity.
- **Update (+10%)**: Pushes updated progress and state.
- **End**: Terminates the Live Activity.

If deployment succeeds, lock the device or simulator to view the Live Activity on the Lock Screen (and the Dynamic Island on supported hardware).

## How it works

1. User taps **Start** in the MAUI UI.
2. C# executes a P/Invoke into the Swift bridge, which calls `Activity.request()` to start a Live Activity with initial attributes and state.
3. WidgetKit renders the Live Activity UI (Lock Screen and Dynamic Island regions) using the context provided.
4. The **Update** button triggers another bridge call that sends new state with `activity.update(using:)`.
5. The **End** button calls a bridge function that ends the activity (`activity.end`), optionally with a final state.

The MAUI layer never talks directly to the widget extension. Communication occurs implicitly through the system-managed Live Activity, identified by its attributes.

## One-time manual setup in Xcode

### Build the Swift bridge (XCFramework)

To rebuild the bridge for devices and the simulator, then combine the results into an XCFramework, run these commands from `native/LiveActivityBridge`:

```bash
xcodebuild archive -scheme LiveActivityBridge -destination "generic/platform=iOS" \
  -archivePath build/ios.xcarchive SKIP_INSTALL=NO BUILD_LIBRARY_FOR_DISTRIBUTION=YES

xcodebuild archive -scheme LiveActivityBridge -destination "generic/platform=iOS Simulator" \
  -archivePath build/sim.xcarchive SKIP_INSTALL=NO BUILD_LIBRARY_FOR_DISTRIBUTION=YES

rm -rf build/LiveActivityBridge.xcframework
xcodebuild -create-xcframework \
  -framework build/ios.xcarchive/Products/usr/local/lib/LiveActivityBridge.framework \
  -framework build/sim.xcarchive/Products/usr/local/lib/LiveActivityBridge.framework \
  -output build/LiveActivityBridge.xcframework
```

Copy `build/LiveActivityBridge.xcframework` into `LiveActivityDemo/Platforms/iOS/`, replacing the existing one. When you change `DemoAttributes.swift`, rebuild the widget extension too, because both use the attributes type.

The project file already contains:

```xml
<ItemGroup Condition="'$(TargetFramework)' == 'net11.0-ios' AND Exists('Platforms/iOS/LiveActivityBridge.xcframework')">
  <NativeReference Include="Platforms/iOS/LiveActivityBridge.xcframework">
    <Kind>Framework</Kind>
    <ForceLoad>true</ForceLoad>
  </NativeReference>
</ItemGroup>
```

So it will be linked automatically when present.

### Create the widget extension target

1. In Xcode, open (or create a workspace containing) your native sources. You can just open the `native/` folder.
2. Select **File > New > Target… > Widget Extension**, and check **Include Live Activity**.
3. Name it, for example `LiveActivityWidget`. It must use a bundle identifier that starts with the MAUI app ID: `com.simplyprofound.maui.liveactivity.`.
4. In the new target's Build Settings or General tab, add a dependency on the Swift packages containing your shared attributes and bridge. For example, add the `LiveActivityBridge` package, or if you separate model code, add that specific package.
5. Replace the template Swift files with those under `native/LiveActivityAppHost/LiveActivityWidget/`.
6. Delete the other template files, such as the control widget and app intent.
7. Set the target's **Minimum Deployments** to iOS 16.1, the same as the app's `SupportedOSPlatformVersion`. If the extension requires a newer iOS version than the app, the Live Activity doesn't appear on older versions.

### Ensure attributes and state types match

Both the bridge and the widget must refer to the *same* ActivityKit attributes type (`DemoAttributes`). Any mismatch means updates won't flow.

### Build the widget

Build the extension in the Release configuration. From `native/LiveActivityAppHost`, run:

```bash
# Simulator
xcodebuild build -project LiveActivityAppHost.xcodeproj -scheme LiveActivityWidgetExtension \
  -configuration Release -destination "generic/platform=iOS Simulator" -derivedDataPath build/DerivedData

# Device: first select your team for both targets (see below)
xcodebuild build -project LiveActivityAppHost.xcodeproj -scheme LiveActivityWidgetExtension \
  -configuration Release -destination "generic/platform=iOS" -derivedDataPath build/DerivedData \
  -allowProvisioningUpdates
```

The extensions are in `build/DerivedData/Build/Products/Release-iphonesimulator/` and `Release-iphoneos/`. A device build must be signed with your team. The `LiveActivityWidgetExtension` scheme also builds the `LiveActivityAppHost` target, so in Xcode, select your team on the **Signing & Capabilities** tab of both targets. The bundle identifiers must start with an app ID that your team owns, so change `com.simplyprofound.maui.liveactivity` in both targets and in `ApplicationId` in the project file. `-allowProvisioningUpdates` lets Xcode create the provisioning profiles with the account you're signed in with. The .NET build copies the extension as it is and doesn't sign it again.

### Place the .appex into the MAUI project

Copy the widget extension bundle **itself** (the `.appex` directory) into:

```text
LiveActivityDemo/Platforms/iOS/PlugIns/
```

Simulator and device appex binaries are not interchangeable. Put each build in its own folder:

| Build | Folder |
|-------|--------|
| Simulator | `LiveActivityDemo/Platforms/iOS/PlugIns/iphonesimulator/LiveActivityWidgetExtension.appex` |
| Device | `LiveActivityDemo/Platforms/iOS/PlugIns/LiveActivityWidgetExtension.appex` |

### Info.plist settings (already present)

The MAUI app's `Platforms/iOS/Info.plist` must contain:

- `NSSupportsLiveActivities` = true
- (Optional) `NSSupportsLiveActivitiesFrequentUpdates` = true for more frequent refresh windows.

Push-based Live Activity updates (via APNs) require additional entitlements not shown here; this sample uses local (in-app) updates only.

## Simulator and device bundling

For iOS builds, the project file bundles either:

- `Platforms/iOS/PlugIns/iphonesimulator/**` when the `RuntimeIdentifier` starts with `iossimulator`.
- Otherwise `Platforms/iOS/PlugIns/**`, excluding the `iphonesimulator` folder.

That keeps the simulator build of the widget separate from a device build, and keeps the extension out of Mac Catalyst builds.

## Recap

1. Build or update the Swift bridge, and copy the XCFramework into `Platforms/iOS/`.
2. Create and build the widget extension in Xcode.
3. Copy the `.appex` into `Platforms/iOS/PlugIns/` (or the simulator subfolder).
4. Build and run the MAUI app, and use the UI buttons to drive the Live Activity.

This process keeps each moving part explicit so you can adapt it to more complex scenarios (multiple activities, richer state models, or APNs integration).

## Notes

- Live Activities need iOS 16.1 or later. On Android, Mac Catalyst, and Windows, the app shows the page, and the buttons report "iOS only".

### Troubleshooting

| Symptom | Likely cause | Fix |
|---------|--------------|-----|
| No Live Activity appears | Wrong appex location | Ensure `.../LiveActivityDemo.app/PlugIns/LiveActivityWidgetExtension.appex` exists in the built app bundle. |
| Live Activity starts but widget UI blank | Attributes type mismatch | Verify the attributes struct name and module are identical in the bridge and the widget extension. |
| Build succeeds but runtime fails to load widget | Using simulator appex on device (or vice versa) | Rebuild the widget for the correct destination and recopy. |
| Multiple simultaneous activities unexpected | Start called repeatedly without End | The sample's **Start** button ends the previous activity first. Do the same wherever you call `LA_Start`. |
| Updates lag / infrequent | System throttling; FrequentUpdates entitlement missing | Add `NSSupportsLiveActivitiesFrequentUpdates` if appropriate. |

Additional debugging tips:

- Use Console.app (macOS) filtering by your bundle ID parts (`LiveActivityWidget` or the main app ID) to inspect ActivityKit and WidgetKit logs.
- Inspect the built app bundle under `bin/Debug/net11.0-ios/<rid>/` to confirm the PlugIns layout.
- Add temporary logging inside the Swift bridge functions to verify calls from C#.

### Extending the sample

Ideas to explore next:

- Add push-based Live Activity updates (APNs) and handle token registration.
- Include a status query function (for example, `LA_Status`) to enumerate active activities for diagnostics.
- Animate progress automatically with a background timer updating through the bridge.
- Expand the Dynamic Island UI regions (compact and minimal) with meaningful icons.

## Styling and assets

The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `LiveActivityDemo/Resources/Fonts`.

## Learn more

- [ActivityKit](https://developer.apple.com/documentation/activitykit)
- [Invoke platform code](https://learn.microsoft.com/dotnet/maui/platform-integration/invoke-platform-code)
