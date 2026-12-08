---
name: .NET MAUI - Map Features
description: Demonstrates Maps features in .NET MAUI 11, including pin clustering, custom pin icons, overlay click events, long press to drop pins, and MapElement visibility toggling.
page_type: sample
languages:
- csharp
- xaml
products:
- dotnet-maui
urlFragment: userinterface-map-features
---

# Map

> [!IMPORTANT]
> On Android and Windows, the map stays blank until you add a map API key. This is how Google Maps and Azure Maps work, not a .NET MAUI issue. See [Before you run](#before-you-run).

These samples show the .NET Multi-platform App UI (.NET MAUI) `Map` control. [WorkingWithMaps](MapDemo/WorkingWithMaps) covers map types, regions, map properties, pins, data-bound pins, polygons, polylines, and circles, plus geocoding and opening the platform's Maps app, with XAML and C# versions of most demos.

[MapClustering](MapClustering) shows the Map features that are new in .NET 11: pin clustering, custom pin icons, long press to drop pins, tappable overlays, and toggling overlay visibility. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/map-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/map-light.png">
  <img alt="The WorkingWithMaps home page, map demo pages, and the MapClustering page on iOS" src="images/map-light.png">
</picture>

For more information about this sample, see [Map](https://learn.microsoft.com/dotnet/maui/user-interface/controls/map).

## Before you run

The `Map` control uses each platform's own maps. Google Maps on Android and Azure Maps on Windows need an API key; without one, they don't load any map tiles. Apple Maps on iOS and Mac Catalyst needs no key.

| Platform | Maps provider | Key you need | Where to put it |
|---|---|---|---|
| Android | Google Maps | Google Maps API key | `Platforms/Android/AndroidManifest.xml` |
| Windows | Azure Maps | Azure Maps subscription key | `MauiProgram.cs` |
| iOS and Mac Catalyst | Apple Maps | None | Nothing to do |

Until you add a key, the apps show a notice on the map that explains what's missing. The notice only appears on Android and Windows, and goes away once the app finds your key.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/map-key-notice-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/map-key-notice-light.png">
  <img alt="The API key notice on the WorkingWithMaps home page, the Map types page, and the MapClustering page on Android" src="images/map-key-notice-light.png">
</picture>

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

## MapClustering features

- **Pin clustering**: set `Map.IsClusteringEnabled` to group nearby pins into cluster markers, with `Pin.ClusteringIdentifier` for separate clustering groups.
- **Cluster tap handling**: handle the `Map.ClusterClicked` event to display cluster details.
- **Custom pin icons**: set `Pin.ImageSource` to use any image as a pin marker.
- **Long press to drop pins**: handle the `Map.MapLongClicked` event to add pins interactively.
- **Overlay click events**: handle `Circle.CircleClicked` and `Polygon.PolygonClicked` to respond to overlay taps.
- **Overlay visibility and layering**: toggle `MapElement.IsVisible` to show or hide overlays without removing them, and set `MapElement.ZIndex` to control their draw order.
- **Animated map navigation**: call `Map.MoveToRegion` with `MapSpan.FromCenterAndRadius` for smooth camera transitions.

## Styling and assets

- `Resources/Styles/Colors.xaml` and `Resources/Styles/Styles.xaml` in each app define the colors and styles, in light and dark pairs.
- The apps use the [Inter](https://rsms.me/inter/) typeface (SIL Open Font License) and [Material Icons Round](https://fonts.google.com/icons) (Apache License 2.0). Their license files are in `Resources/Fonts`.
- The MapClustering custom pin icons are [3D Fluent Emoji](https://github.com/microsoft/fluentui-emoji) by Microsoft (MIT License). The license file is in `Resources/Images/Emoji`.
