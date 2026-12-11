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

.NET MAUI + iOS Live Activity (Manual Xcode Integration)
================================================================

This sample shows how a .NET MAUI app (`LiveActivityDemo`) starts, updates, and ends an iOS **Live Activity**. Because **ActivityKit** and **WidgetKit** are Swift-only, we integrate native Swift code through:

1. A small Swift bridge compiled as an **XCFramework** (P/Invoke surface for C#).
2. A **Widget Extension (.appex)** implemented in SwiftUI that renders the Live Activity / Dynamic Island UI.

The page lists the steps to try, shows the status of the Live Activity, and has **Start**, **Update (+10%)**, and **End** buttons. It supports light and dark themes. Live Activities need iOS 16.1 or later; on Android, Mac Catalyst, and Windows the app shows the page, and the buttons report "iOS only".

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/liveactivity-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/liveactivity-light.png">
  <img alt="The Live Activity page on iOS after an update, and on Android" src="images/liveactivity-light.png">
</picture>

The sample includes prebuilt copies of the Swift bridge (`Platforms/iOS/LiveActivityBridge.xcframework`) and a Release build of the widget extension for the iOS simulator (`Platforms/iOS/PlugIns/iphonesimulator/`), so you can run it in the simulator without opening Xcode or rebuilding the Swift artifacts. You still need Xcode installed, because the .NET MAUI iOS build uses its SDK and tools.

To run the sample on a device, build the widget extension for devices and sign it with your own team, as described in [Build the Widget](#34-build-the-widget). A device extension must be signed, and the .NET build doesn't sign it for you, so the sample doesn't include one. Without it, the app still runs on a device, but no Live Activity appears.

The app uses the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `LiveActivityDemo/Resources/Fonts`.

Everything below explains the Xcode workflow that produced the native artifacts used in this sample.

## 1. Folder & Component Overview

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

* The **MAUI app** owns runtime logic and calls exported C functions (e.g., `LA_Start`, `LA_Update`, `LA_End`) defined in the Swift bridge.
* The **Swift bridge** isolates ActivityKit usage and exposes only C-compatible entry points.
* The **Widget Extension** (WidgetKit) uses the same attributes & state model to render Lock Screen / Dynamic Island content.
* The **.appex** bundle must end up at `LiveActivityDemo.app/PlugIns/<YourWidget>.appex` inside the final iOS app bundle.

---

## 2. How It Works (Lifecycle Flow)

1. User taps **Start** in the MAUI UI.
2. C# executes a P/Invoke into the Swift bridge which calls `Activity.request()` to start a Live Activity with initial attributes/state.
3. WidgetKit renders the Live Activity UI (Lock Screen + Dynamic Island regions) using the context provided.
4. **Update** button triggers another bridge call that sends new state via `activity.update(using:)`.
5. **End** button calls a bridge function that ends the activity (`activity.end`) optionally with a final state.

The MAUI layer never talks directly to the Widget extension—communication occurs implicitly through the system-managed Live Activity identified by its attributes.

---

## 3. One-Time Manual Setup in Xcode

### 3.1 Build the Swift Bridge (XCFramework)

Build the package for devices and for the simulator, and combine the results into an XCFramework. From `native/LiveActivityBridge`, run:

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
<ItemGroup Condition="Exists('Platforms/iOS/LiveActivityBridge.xcframework')">
  <NativeReference Include="Platforms/iOS/LiveActivityBridge.xcframework">
    <Kind>Framework</Kind>
    <ForceLoad>true</ForceLoad>
  </NativeReference>
</ItemGroup>
```

So it will be linked automatically when present.

### 3.2 Create the Widget Extension Target

1. In Xcode, open (or create a workspace containing) your native sources (you can just open the `native/` folder).
2. File → New → Target… → **Widget Extension** → Check **Include Live Activity**.
3. Name it (e.g.) `LiveActivityWidget` (must use a bundle identifier that starts with the MAUI app id: `com.simplyprofound.maui.liveactivity.`).
4. In the new target’s Build Settings / General, add a dependency on the Swift package(s) containing your shared attributes & bridge (e.g. add the `LiveActivityBridge` package; or if you separate model code, add that specific package).
5. Replace the template Swift files with those under: `native/LiveActivityAppHost/LiveActivityWidget/`, and delete the other template files, such as the control widget and app intent.
6. Set the target's **Minimum Deployments** to iOS 16.1, the same as the app's `SupportedOSPlatformVersion`. If the extension requires a newer iOS version than the app, the Live Activity doesn't appear on older versions.

### 3.3 Ensure Attributes & State Types Match

Both the bridge and the widget must refer to the *same* ActivityKit attributes type (e.g., a `DemoAttributes` struct). Any mismatch means updates won’t flow.

### 3.4 Build the Widget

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

### 3.5 Place the `.appex` Into the MAUI Project

Copy the widget extension bundle **itself** (the `.appex` directory) into:

```
LiveActivityDemo/Platforms/iOS/PlugIns/
```

Simulator and device appex binaries are not interchangeable. Put each build in its own folder:

| Build | Folder |
|-------|--------|
| Simulator | `LiveActivityDemo/Platforms/iOS/PlugIns/iphonesimulator/LiveActivityWidgetExtension.appex` |
| Device | `LiveActivityDemo/Platforms/iOS/PlugIns/LiveActivityWidgetExtension.appex` |

### 3.6 Info.plist Settings (Already Present)

The MAUI app’s `Platforms/iOS/Info.plist` must contain:

* `NSSupportsLiveActivities` = true
* (Optional) `NSSupportsLiveActivitiesFrequentUpdates` = true for more frequent refresh windows.

Push-based Live Activity updates (via APNs) require additional entitlements not shown here; this sample uses local (in-app) updates only.

---

## 4. Building & Running the MAUI App

From the `LiveActivityDemo` project folder, build with the appropriate TFM and runtime:

```bash
dotnet build -t:Run -f net11.0-ios -r iossimulator-arm64  # Simulator
dotnet build -t:Run -f net11.0-ios -r ios-arm64           # Device (adjust runtime if needed)
```

Buttons on the main page:

* Start – creates a new Live Activity.
* Update – pushes updated progress/state.
* End – terminates the Live Activity.

If deployment succeeds, lock the device / simulator to view the Live Activity on the Lock Screen (and Dynamic Island on supported hardware).

---

## 5. Simulator vs Device Bundling

For iOS builds, the project file bundles either:

* `Platforms/iOS/PlugIns/iphonesimulator/**` when the `RuntimeIdentifier` starts with `iossimulator`.
* Otherwise `Platforms/iOS/PlugIns/**`, excluding the `iphonesimulator` folder.

That keeps the simulator build of the widget separate from a device build, and keeps the extension out of Mac Catalyst builds.

---

## 6. Troubleshooting

| Symptom | Likely Cause | Fix |
|---------|--------------|-----|
| No Live Activity appears | Wrong appex location | Ensure `.../LiveActivityDemo.app/PlugIns/LiveActivityWidget.appex` exists in the built app bundle. |
| Live Activity starts but widget UI blank | Attributes type mismatch | Verify the attributes struct name & module are identical in bridge & widget extension. |
| Build succeeds but runtime fails to load widget | Using simulator appex on device (or vice versa) | Rebuild the widget for the correct destination and recopy. |
| Multiple simultaneous activities unexpected | Start called repeatedly without End | The sample's **Start** button ends the previous activity first. Do the same wherever you call `LA_Start`. |
| Updates lag / infrequent | System throttling; FrequentUpdates entitlement missing | Add `NSSupportsLiveActivitiesFrequentUpdates` if appropriate. |

Additional debugging tips:

* Use Console.app (macOS) filtering by your bundle id parts (`LiveActivityWidget` or main app id) to inspect ActivityKit / WidgetKit logs.
* Inspect the built app bundle under `bin/Debug/net11.0-ios/<rid>/` to confirm the PlugIns layout.
* Add temporary logging inside the Swift bridge functions to verify calls from C#.

---

## 7. Extending the Sample

Ideas to explore next:

* Add push-based Live Activity updates (APNs) and handle token registration.
* Include a status query function (e.g., `LA_Status`) to enumerate active activities for diagnostics.
* Animate progress automatically with a background timer updating via the bridge.
* Expand the Dynamic Island UI regions (compact / minimal) with meaningful icons.

---

## 8. Recap

1. Build / update the Swift bridge → copy XCFramework into `Platforms/iOS/`.
2. Create and build the Widget Extension in Xcode.
3. Copy the `.appex` into `Platforms/iOS/PlugIns/` (or the simulator subfolder).
4. Build & run the MAUI app; use the UI buttons to drive the Live Activity.

This process keeps each moving part explicit so you can adapt it to more complex scenarios (multiple activities, richer state models, or APNs integration).
