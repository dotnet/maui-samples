namespace AbsoluteLayoutDemos.Views.Code;

// The page chrome shared by the C# demo pages: a header with the demo's title and description,
// above a card that holds the layout. The layout you pass in is used as is.
// The XAML pages declare the same header and card in markup.
static class DemoChrome
{
    // cardBehind draws the card behind the layout instead of around it. Demos that size their layout in SizeChanged need this:
    // on iOS, inside a Border, the size requests that SizeChanged sets aren't applied.
    // See https://github.com/dotnet/maui/issues/40808
    public static View Create(string title, string description, View layout, bool cardBehind = false)
    {
        var titleLabel = new Label { Text = title, Style = AppResources.Style("Title1") };
        SemanticProperties.SetHeadingLevel(titleLabel, SemanticHeadingLevel.Level1);

        var header = new VerticalStackLayout
        {
            Style = AppResources.Style("DemoHeader"),
            Children =
            {
                new Label { Text = "AbsoluteLayout · C#", Style = AppResources.Style("Eyebrow") },
                titleLabel,
                new Label { Text = description, Style = AppResources.Style("Lead") }
            }
        };

        var surface = new Border
        {
            Style = AppResources.Style("LayoutSurface"),
            Content = cardBehind ? null : layout
        };

        var grid = new Grid
        {
            Style = AppResources.Style("DemoLayout"),
            RowDefinitions = { new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star) }
        };
        grid.Add(header);
        grid.Add(surface, 0, 1);
        if (cardBehind)
            grid.Add(layout, 0, 1);
        return grid;
    }
}
