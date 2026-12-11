namespace WorkingWithMaps.Views.Code;

// The page chrome shared by the C# demo pages: a header with the demo's API, title, and description,
// above a card that holds the demo. The views you pass in are used as is.
// The XAML pages declare the same header and card in markup.
static class DemoChrome
{
    // A map page: the map fills a rounded card, and the optional controls sit below it.
    public static View Create(string api, string title, string description, View map, View controls = null)
    {
        var surface = new Border
        {
            Style = AppResources.Style("LayoutSurface"),
            Content = map
        };

        var grid = new Grid
        {
            Style = AppResources.Style("DemoLayout"),
            RowDefinitions = { new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star) }
        };
        grid.Add(CreateHeader(api, title, description));
        grid.Add(surface, 0, 1);

        // Shows only when this platform needs a map API key that isn't set.
        grid.Add(new MapKeyNotice(), 0, 1);

        if (controls is not null)
        {
            grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            grid.Add(controls, 0, 2);
        }

        return grid;
    }

    // A page without a map: the content sits in a padded card, and the page scrolls.
    public static View CreateForm(string api, string title, string description, View content)
    {
        var surface = new Border
        {
            Style = AppResources.Style("DemoSurface"),
            Content = content
        };

        var grid = new Grid
        {
            Style = AppResources.Style("DemoLayout"),
            RowDefinitions = { new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto) }
        };
        grid.Add(CreateHeader(api, title, description));
        grid.Add(surface, 0, 1);

        return new ScrollView { Content = grid };
    }

    static VerticalStackLayout CreateHeader(string api, string title, string description)
    {
        var titleLabel = new Label { Text = title, Style = AppResources.Style("Title1") };
        SemanticProperties.SetHeadingLevel(titleLabel, SemanticHeadingLevel.Level1);

        return new VerticalStackLayout
        {
            Style = AppResources.Style("DemoHeader"),
            Children =
            {
                new Label { Text = $"{api} · C#", Style = AppResources.Style("Eyebrow") },
                titleLabel,
                new Label { Text = description, Style = AppResources.Style("Lead") }
            }
        };
    }
}
