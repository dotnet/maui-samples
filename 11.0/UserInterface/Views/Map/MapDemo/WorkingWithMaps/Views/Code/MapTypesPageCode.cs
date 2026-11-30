using Microsoft.Maui.Maps;
using Map = Microsoft.Maui.Controls.Maps.Map;

namespace WorkingWithMaps.Views.Code;

public class MapTypesPageCode : ContentPage
{
    Map map;
    public MapTypesPageCode()
    {
        Title = "Map types";

        map = new Map();

        // Create a Slider for zoom
        Slider slider = new Slider(1, 18, 12);
        SemanticProperties.SetDescription(slider, "Zoom level");
        slider.ValueChanged += (sender, e) =>
        {
            double zoomLevel = e.NewValue; // between 1 and 18
            double latlongDegrees = 360 / Math.Pow(2, zoomLevel);
            if (map.VisibleRegion != null)
            {
                map.MoveToRegion(new MapSpan(map.VisibleRegion.Center, latlongDegrees, latlongDegrees));
            }
        };

        // Create buttons
        Button streetButton = new Button { Text = "Street", Style = AppResources.Style("TonalButton") };
        Button satelliteButton = new Button { Text = "Satellite", Style = AppResources.Style("TonalButton") };
        Button hybridButton = new Button { Text = "Hybrid", Style = AppResources.Style("TonalButton") };

        streetButton.Clicked += OnButtonClicked;
        satelliteButton.Clicked += OnButtonClicked;
        hybridButton.Clicked += OnButtonClicked;

        Grid buttons = new Grid
        {
            ColumnSpacing = 8,
            ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star) }
        };
        buttons.Add(streetButton, 0);
        buttons.Add(satelliteButton, 1);
        buttons.Add(hybridButton, 2);

        // Zoom out and zoom in icons on either side of the slider
        Grid zoom = new Grid
        {
            ColumnSpacing = 8,
            ColumnDefinitions = { new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto) }
        };
        zoom.Add(CreateIcon(MaterialIcons.ZoomOut), 0);
        zoom.Add(slider, 1);
        zoom.Add(CreateIcon(MaterialIcons.ZoomIn), 2);

        // Build the page
        VerticalStackLayout controls = new VerticalStackLayout { Spacing = 12 };
        controls.Add(zoom);
        controls.Add(buttons);
        Content = DemoChrome.Create(
            "MapType",
            "Map types",
            "Drag the slider to zoom with MoveToRegion, and set the MapType to show a street, satellite, or hybrid map.",
            map,
            controls);
    }

    void OnButtonClicked(object sender, EventArgs e)
    {
        Button button = sender as Button;
        switch (button.Text)
        {
            case "Street":
                map.MapType =   MapType.Street;
                break;
            case "Satellite":
                map.MapType = MapType.Satellite;
                break;
            case "Hybrid":
                map.MapType = MapType.Hybrid;
                break;
        }
    }

    static Label CreateIcon(string glyph)
    {
        Label icon = new Label { Text = glyph, Style = AppResources.Style("Icon") };
        icon.SetAppThemeColor(Label.TextColorProperty, AppResources.Color("TextSecondaryLight"), AppResources.Color("TextSecondaryDark"));
        return icon;
    }
}
