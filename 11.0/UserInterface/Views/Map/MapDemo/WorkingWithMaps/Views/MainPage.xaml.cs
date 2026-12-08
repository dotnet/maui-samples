using System.Windows.Input;
using WorkingWithMaps.Models;

namespace WorkingWithMaps.Views;

public partial class MainPage : ContentPage
{
    public ICommand NavigateCommand { get; set; }

    public IReadOnlyList<DemoInfo> Demos { get; } =
    [
        new("Map types", "Zoom with MoveToRegion and switch the MapType", MaterialIcons.Layers,
            typeof(MapTypesPage), typeof(Code.MapTypesPageCode)),
        new("Map region", "Open the map on a MapSpan", MaterialIcons.ZoomInMap,
            typeof(MapRegionPage), typeof(Code.MapRegionPageCode)),
        new("Map properties", "Scroll, zoom, user location, and traffic", MaterialIcons.Tune,
            typeof(MapPropertiesPage)),
        new("Pins", "Add Pins and handle MarkerClicked and InfoWindowClicked", MaterialIcons.PushPin,
            typeof(PinPage), typeof(Code.PinPageCode)),
        new("Pin collection", "Bind pins with ItemsSource and ItemTemplate", MaterialIcons.PinDrop,
            typeof(PinItemsSourcePage)),
        new("Polygons and polylines", "Outline areas and routes with MapElements", MaterialIcons.Polyline,
            typeof(PolygonsPage), typeof(Code.PolygonsPageCode)),
        new("Circle", "Highlight a circular area with a Circle", MaterialIcons.RadioButtonUnchecked,
            typeof(CirclePage), typeof(Code.CirclePageCode)),
        new("Geocoding", "Turn addresses into coordinates and back", MaterialIcons.TravelExplore,
            typeof(GeocoderPage), typeof(Code.GeocoderPageCode)),
        new("Native maps app", "Open a location or directions with Launcher", MaterialIcons.Directions,
            typeof(MapAppPage), typeof(Code.MapAppPageCode)),
    ];

    public MainPage()
    {
        InitializeComponent();

        NavigateCommand = new Command<Type>(async (Type pageType) =>
        {
            Page page = (Page)Activator.CreateInstance(pageType);
            await Navigation.PushAsync(page);
        });

        BindingContext = this;
    }
}
