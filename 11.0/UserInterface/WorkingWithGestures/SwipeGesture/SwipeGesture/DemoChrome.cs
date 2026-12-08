namespace SwipeGesture;

// The page chrome shared by the C# demo pages: a header with the demo's title and description,
// above a card that holds the demo, and a hint below it. The view you pass in is used as is.
// The XAML pages declare the same header, card, and hint in markup.
static class DemoChrome
{
    public const string BackSwipeHint = "On iOS 26 and later, a swipe right can start the system back gesture. Let go early to stay on this page.";

    public static View Create(string title, string description, View demo, string hint = BackSwipeHint)
    {
        var titleLabel = new Label { Text = title, Style = AppResources.Style("Title1") };
        SemanticProperties.SetHeadingLevel(titleLabel, SemanticHeadingLevel.Level1);

        var header = new VerticalStackLayout
        {
            Style = AppResources.Style("DemoHeader"),
            Children =
            {
                new Label { Text = "SwipeGestureRecognizer · C#", Style = AppResources.Style("Eyebrow") },
                titleLabel,
                new Label { Text = description, Style = AppResources.Style("Lead") }
            }
        };

        var surface = new Border
        {
            Style = AppResources.Style("DemoSurface"),
            Content = demo
        };

        var hintBorder = new Border
        {
            Style = AppResources.Style("Hint"),
            Content = new Label { Text = hint, Style = AppResources.Style("HintLabel") }
        };

        var grid = new Grid
        {
            Style = AppResources.Style("DemoLayout"),
            RowDefinitions =
            {
                new RowDefinition(GridLength.Auto),
                new RowDefinition(GridLength.Star),
                new RowDefinition(GridLength.Auto)
            }
        };
        grid.Add(header);
        grid.Add(surface, 0, 1);
        grid.Add(hintBorder, 0, 2);
        return grid;
    }
}
