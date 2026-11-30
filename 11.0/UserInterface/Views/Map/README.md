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

These samples show the .NET Multi-platform App UI (.NET MAUI) `Map` control. [WorkingWithMaps](MapDemo/WorkingWithMaps) covers map types, regions, map properties, pins, data-bound pins, polygons, polylines, and circles, plus geocoding and opening the platform's Maps app, with XAML and C# versions of most demos.

[MapClustering](MapClustering) shows the Map features that are new in .NET 11: pin clustering, custom pin icons, long press to drop pins, tappable overlays, and toggling overlay visibility. The screenshots below follow your GitHub theme.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/map-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="images/map-light.png">
  <img alt="The WorkingWithMaps home page, map demo pages, and the MapClustering page on iOS and Android" src="images/map-light.png">
</picture>

For more information about this sample, see [Map](https://learn.microsoft.com/dotnet/maui/user-interface/controls/map).

## Requirements

- Android: add your Google Maps API key to `Platforms/Android/AndroidManifest.xml` (replace `INSERT_MAP_API_KEY_HERE`). Without a key, the map is blank.
- iOS and Mac Catalyst: no additional configuration is required.
- MapClustering doesn't support Windows yet.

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
