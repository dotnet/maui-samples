namespace WorkingWithFonts;

// The page chrome of the C# demo page: a header with the demo's title and description,
// a card that holds the demo, and a hint below it. The view you pass in is used as is.
// The XAML page declares the same header, card, and hint in markup.
static class DemoChrome
{
    public static View Create(string title, string description, View demo, string hint)
    {
        var titleLabel = new Label { Text = title, Style = AppResources.Style("Title1") };
        SemanticProperties.SetHeadingLevel(titleLabel, SemanticHeadingLevel.Level1);

        var header = new VerticalStackLayout
        {
            Style = AppResources.Style("DemoHeader"),
            Children =
            {
                new Label { Text = "Label fonts · C#", Style = AppResources.Style("Eyebrow") },
                titleLabel,
                new Label { Text = description, Style = AppResources.Style("Lead") }
            }
        };

        var surface = new Border
        {
            Style = AppResources.Style("DemoSurface"),
            Content = demo
        };

        var hintCallout = new Border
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
                new RowDefinition(GridLength.Auto),
                new RowDefinition(GridLength.Auto)
            }
        };
        grid.Add(header);
        grid.Add(surface, 0, 1);
        grid.Add(hintCallout, 0, 2);
        return new ScrollView { Content = grid };
    }
}
