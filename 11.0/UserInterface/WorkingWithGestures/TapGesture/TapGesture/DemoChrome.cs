namespace TapGesture;

// The page chrome shared by the C# demo pages: a header with the demo's title and description,
// above a card that holds the demo. The view you pass in is used as is.
// The XAML page declares the same header and card in markup.
static class DemoChrome
{
    public static View Create(string title, string description, View demo)
    {
        var titleLabel = new Label { Text = title, Style = AppResources.Style("Title1") };
        SemanticProperties.SetHeadingLevel(titleLabel, SemanticHeadingLevel.Level1);

        var header = new VerticalStackLayout
        {
            Style = AppResources.Style("DemoHeader"),
            Children =
            {
                new Label { Text = "TapGestureRecognizer · C#", Style = AppResources.Style("Eyebrow") },
                titleLabel,
                new Label { Text = description, Style = AppResources.Style("Lead") }
            }
        };

        var surface = new Border
        {
            Style = AppResources.Style("TapDemoSurface"),
            Content = demo
        };

        // The tabs have no navigation bar, so the header gets a little more room at the top.
        var grid = new Grid
        {
            Style = AppResources.Style("DemoLayout"),
            Padding = new Thickness(20, 16, 20, 24),
            RowDefinitions = { new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto) }
        };
        grid.Add(header);
        grid.Add(surface, 0, 1);
        return grid;
    }
}
