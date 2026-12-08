namespace GridDemos.Views.Code;

// The page chrome shared by the C# demo pages: a header with the demo's title and description,
// above a card that holds the layout. The layout you pass in is used as is.
// The XAML pages declare the same header and card in markup.
static class DemoChrome
{
    // cardPadding insets the layout from the card's rounded corners, for layouts that fill the card.
    public static View Create(string title, string description, View layout, double cardPadding = 0)
    {
        var titleLabel = new Label { Text = title, Style = AppResources.Style("Title1") };
        SemanticProperties.SetHeadingLevel(titleLabel, SemanticHeadingLevel.Level1);

        var header = new VerticalStackLayout
        {
            Style = AppResources.Style("DemoHeader"),
            Children =
            {
                new Label { Text = "Grid · C#", Style = AppResources.Style("Eyebrow") },
                titleLabel,
                new Label { Text = description, Style = AppResources.Style("Lead") }
            }
        };

        var surface = new Border
        {
            Style = AppResources.Style("LayoutSurface"),
            Padding = cardPadding,
            Content = layout
        };

        var grid = new Grid
        {
            Style = AppResources.Style("DemoLayout"),
            RowDefinitions = { new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star) }
        };
        grid.Add(header);
        grid.Add(surface, 0, 1);
        return grid;
    }
}
