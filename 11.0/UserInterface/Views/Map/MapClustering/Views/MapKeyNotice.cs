#if ANDROID
using Android.Content.PM;
#endif

namespace MapClustering.Views;

// Not part of the Map API that this sample demonstrates. It explains why a map is blank.
// Android (Google Maps) and Windows (Azure Maps) only show map tiles after you add an API key.
// iOS and Mac Catalyst (Apple Maps) don't need a key, so the notice never shows there.
// The notice is also hidden as soon as a key is set.
public class MapKeyNotice : Border
{
    const string SetupGuideUrl = "https://learn.microsoft.com/dotnet/maui/user-interface/controls/map#platform-configuration";

    static readonly (string Title, string Message)? missingKey = FindMissingKey();

    public MapKeyNotice()
    {
        IsVisible = missingKey is not null;
        if (missingKey is not { } notice)
            return;

        Style = AppResources.Style("Card");
        Margin = 12;
        VerticalOptions = LayoutOptions.Center;

        var icon = new Border
        {
            Style = AppResources.Style("IconTile"),
            Background = AppResources.Color("Orange"),
            Content = new Label { Text = MaterialIcons.Key, Style = AppResources.Style("Icon"), FontSize = 22, TextColor = Colors.White }
        };

        var title = new Label { Text = notice.Title, Style = AppResources.Style("Headline"), VerticalOptions = LayoutOptions.Center };
        SemanticProperties.SetHeadingLevel(title, SemanticHeadingLevel.Level2);

        var setupGuide = new Button { Text = "Open the setup guide", Style = AppResources.Style("TonalButton"), HorizontalOptions = LayoutOptions.Start };
        setupGuide.Clicked += async (sender, e) => await Browser.Default.OpenAsync(SetupGuideUrl, BrowserLaunchMode.SystemPreferred);

        var layout = new Grid
        {
            ColumnDefinitions = { new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star) },
            RowDefinitions = { new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto) },
            ColumnSpacing = 14,
            RowSpacing = 12
        };
        layout.Add(icon, 0, 0);
        layout.Add(title, 1, 0);
        layout.AddWithSpan(new Label { Text = notice.Message, Style = AppResources.Style("BodySecondary") }, 1, 0, 1, 2);
        layout.AddWithSpan(setupGuide, 2, 0, 1, 2);
        Content = layout;
    }

    static (string Title, string Message)? FindMissingKey()
    {
#if ANDROID
        // The Google Maps key is the com.google.android.geo.API_KEY value in Platforms/Android/AndroidManifest.xml.
        var context = global::Android.App.Application.Context;
        var packageManager = context.PackageManager!;
        var appInfo = OperatingSystem.IsAndroidVersionAtLeast(33)
            ? packageManager.GetApplicationInfo(context.PackageName!, PackageManager.ApplicationInfoFlags.Of((long)PackageInfoFlags.MetaData))
            : packageManager.GetApplicationInfo(context.PackageName!, PackageInfoFlags.MetaData);

        if (IsMissing(appInfo.MetaData?.GetString("com.google.android.geo.API_KEY"), "INSERT_MAP_API_KEY_HERE"))
            return ("Add a Google Maps API key",
                "Maps stay blank on Android until you add your key. In Platforms/Android/AndroidManifest.xml, replace INSERT_MAP_API_KEY_HERE with your key, then rebuild the app.");
#elif WINDOWS
        // The Azure Maps key is the token passed to UseMapServiceToken in MauiProgram.cs.
        if (IsMissing(Microsoft.Maui.ApplicationModel.Platform.MapServiceToken, "INSERT_AZURE_MAPS_KEY_HERE"))
            return ("Add an Azure Maps key",
                "Maps stay blank on Windows until you add your key. In MauiProgram.cs, replace INSERT_AZURE_MAPS_KEY_HERE with your key, then rebuild the app.");
#endif
        return null;
    }

    static bool IsMissing(string? key, string placeholder) =>
        string.IsNullOrWhiteSpace(key) || key == placeholder;
}
