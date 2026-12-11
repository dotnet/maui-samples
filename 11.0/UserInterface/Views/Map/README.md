---
name: .NET MAUI - Map Features
description: Shows the .NET MAUI Map control, with map types, pins, shapes, and geocoding, plus .NET 11 pin clustering, custom pin icons, and map events.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: userinterface-map-features
---

# Map

These .NET Multi-platform App UI (.NET MAUI) samples show the `Map` control: map types, regions, pins, shapes, and geocoding, plus the Map features that are new in .NET 11, such as pin clustering and custom pin icons.

![The WorkingWithMaps home page, the Pins and Polygons and polylines pages, and the MapClustering page on iOS, in the light theme on the left and the dark theme on the right](images/map-hero.png)

> [!IMPORTANT]
> On Android and Windows, the map stays blank until you add a map API key. This is how Google Maps and Azure Maps work, not a .NET MAUI issue. See [Before you run](#before-you-run).

## What's in the sample

- **[WorkingWithMaps](MapDemo/WorkingWithMaps)**: map types, regions, map properties, pins, data-bound pins, polygons, polylines, and circles, plus geocoding and opening the platform's Maps app. Most demos have a XAML and a C# version.
- **[MapClustering](MapClustering)**: the Map features that are new in .NET 11:
  - **Pin clustering**: set `Map.IsClusteringEnabled` to group nearby pins into cluster markers, with `Pin.ClusteringIdentifier` for separate clustering groups.
  - **Cluster tap handling**: handle the `Map.ClusterClicked` event to display cluster details.
  - **Custom pin icons**: set `Pin.ImageSource` to use any image as a pin marker.
  - **Long press to drop pins**: handle the `Map.MapLongClicked` event to add pins interactively.
  - **Overlay click events**: handle `Circle.CircleClicked` and `Polygon.PolygonClicked` to respond to overlay taps.
  - **Overlay visibility and layering**: toggle `MapElement.IsVisible` to show or hide overlays without removing them, and set `MapElement.ZIndex` to control their draw order.
  - **Animated map navigation**: call `Map.MoveToRegion` with `MapSpan.FromCenterAndRadius` for smooth camera transitions.

## Run the sample

1. Set up .NET MAUI development as described in [Install .NET MAUI](https://learn.microsoft.com/dotnet/maui/get-started/installation): the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the .NET MAUI workload, and the tools for your target platform, such as an Android emulator or device, or Xcode on a Mac for iOS and Mac Catalyst.
1. For Android or Windows, add your map API key as described in [Before you run](#before-you-run). iOS and Mac Catalyst don't need a key.
1. Open `MapDemo/WorkingWithMaps.sln` or `MapClustering.sln` in Visual Studio or Visual Studio Code, or run an app from this folder:

   ```bash
   dotnet build MapDemo/WorkingWithMaps/WorkingWithMaps.csproj -t:Run -f net11.0-android
   dotnet build MapClustering/MapClustering.csproj -t:Run -f net11.0-android
   ```

   For other platforms, use `net11.0-ios`, `net11.0-maccatalyst`, or `net11.0-windows10.0.19041.0`.

## Before you run

The `Map` control uses each platform's own maps. Google Maps on Android and Azure Maps on Windows need an API key; without one, they don't load any map tiles. Apple Maps on iOS and Mac Catalyst needs no key.

| Platform | Maps provider | Key you need | Where to put it |
|---|---|---|---|
| Android | Google Maps | Google Maps API key | `Platforms/Android/AndroidManifest.xml` |
| Windows | Azure Maps | Azure Maps subscription key | `MauiProgram.cs` |
| iOS and Mac Catalyst | Apple Maps | None | Nothing to do |

Until you add a key, the apps show a notice on the map that explains what's missing. The notice only appears on Android and Windows, and goes away once the app finds your key.

![The API key notice on the WorkingWithMaps home page, the Map types page, and the MapClustering page on Android, in the light theme on the left and the dark theme on the right](images/map-key-notice-hero.png)

Each app has its own key placeholders, so add your keys to WorkingWithMaps and MapClustering separately. Don't commit your keys to source control.

### Android

1. Create a Google Maps API key, and enable **Maps SDK for Android** for its Google Cloud project. For more information, see [Set up in the Google Cloud Console](https://developers.google.com/maps/documentation/android-sdk/cloud-setup) and [Use API keys](https://developers.google.com/maps/documentation/android-sdk/get-api-key).
1. In `Platforms/Android/AndroidManifest.xml`, replace `INSERT_MAP_API_KEY_HERE` with your key:

    ```xml
    <meta-data android:name="com.google.android.geo.API_KEY" android:value="YOUR_GOOGLE_MAPS_API_KEY" />
    ```

1. Rebuild and run the app.

If the map is still blank after you add a key, look in the device log (logcat) for a `Google Android Maps SDK: Authorization failure` error. Check that Maps SDK for Android is enabled for the key's project. If you restricted the key to Android apps, add the app's package name (`com.companyname.workingwithmaps` or `com.companyname.mapclustering`) and your signing certificate's SHA-1 fingerprint.

### Windows

1. Create an Azure Maps account and copy one of its subscription keys. For more information, see [Manage authentication in Azure Maps](https://learn.microsoft.com/azure/azure-maps/how-to-manage-authentication).
1. In `MauiProgram.cs`, replace `INSERT_AZURE_MAPS_KEY_HERE` with your key:

    ```csharp
    .ConfigureEssentials(essentials => essentials.UseMapServiceToken("YOUR_AZURE_MAPS_KEY"))
    ```

1. Rebuild and run the app.

On Windows, the map shows pins, but not polygons, polylines, circles, or the user's location. The MapClustering features (clustering, long press, and overlay taps) aren't supported on Windows yet.

### iOS and Mac Catalyst

No key or extra setup is needed.

For more information, see [Platform configuration](https://learn.microsoft.com/dotnet/maui/user-interface/controls/map#platform-configuration) in the .NET MAUI Map documentation.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` in each app define the colors and styles, in light and dark pairs.
- The apps use the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The MapClustering custom pin icons are [3D Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License). The license file is in `Resources/Images/Emoji`.

## Learn more

- [Map](https://learn.microsoft.com/dotnet/maui/user-interface/controls/map)
- [Map platform configuration](https://learn.microsoft.com/dotnet/maui/user-interface/controls/map#platform-configuration)
