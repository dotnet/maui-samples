using Microsoft.Maui.Maps;
using Map = Microsoft.Maui.Controls.Maps.Map;

namespace WorkingWithMaps.Views.Code;

public class MapRegionPageCode : ContentPage
{
    public MapRegionPageCode()
    {
        Title = "Map region";

        Location location = new Location(36.9628066, -122.0194722);
        MapSpan mapSpan = new MapSpan(location, 0.01, 0.01);
        //MapSpan mapSpan = MapSpan.FromCenterAndRadius(position, Distance.FromKilometers(0.444));

        Map map = new Map(mapSpan);

        Content = DemoChrome.Create(
            "MapSpan",
            "Map region",
            "A MapSpan passed to the Map constructor centers the map on Santa Cruz and spans 0.01 degrees of latitude and longitude.",
            map);
    }
}
