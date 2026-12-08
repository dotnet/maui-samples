namespace ScaleAndRotate;

// The page chrome shared by the C# demo pages: a header with the API name, the demo's title and
// a description, above a card that holds the demo. The demo you pass in is used as is.
// ScaleAndRotatePage.xaml declares the same header and card in markup.
static class DemoChrome
{
    public static View Create(string eyebrow, string title, string description, View demo)
    {
        var titleLabel = new Label { Text = title, Style = AppResources.Style("Title1") };
        SemanticProperties.SetHeadingLevel(titleLabel, SemanticHeadingLevel.Level1);

        var header = new VerticalStackLayout
        {
            Style = AppResources.Style("DemoHeader"),
            Children =
            {
                new Label { Text = eyebrow, Style = AppResources.Style("Eyebrow") },
                titleLabel,
                new Label { Text = description, Style = AppResources.Style("Lead") }
            }
        };

        var surface = new Border
        {
            Style = AppResources.Style("LayoutSurface"),
            Content = demo
        };

        var grid = new Grid
        {
            Style = AppResources.Style("DemoLayout"),
            RowDefinitions = { new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star) }
        };
        grid.Add(header);
        grid.Add(surface, 0, 1);

        // Scrolls only when the window is too short for the preview and the controls.
        return new ScrollView { Content = grid };
    }

    // A dashed outline that sits behind the transformed label and shows its untransformed bounds.
    // The returned Grid takes the label's place in the page layout and keeps the preview at least
    // 200 tall, so the label stays visible on short windows.
    public static Grid WithOutline(Label label) => new Grid
    {
        MinimumHeightRequest = 200,
        Children =
        {
            new Grid
            {
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center,
                Children = { new Border { Style = AppResources.Style("TransformOutline") }, label }
            }
        }
    };
}
