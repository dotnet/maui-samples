namespace BehaviorsDemos;

// The page chrome shared by the C# demo pages: a header with the demo's title and description,
// above a card that holds the demo. The view you pass in is used as is.
// The XAML pages declare the same header and card in markup.
static class DemoChrome
{
    // For short forms: the card is as tall as its content.
    public static View Create(string eyebrow, string title, string description, View demo) =>
        Build(eyebrow, title, description, demo, "DemoSurface", GridLength.Auto);

    // For lists: the card fills the rest of the page and has no padding.
    public static View CreateList(string eyebrow, string title, string description, View list) =>
        Build(eyebrow, title, description, list, "ListSurface", GridLength.Star);

    static View Build(string eyebrow, string title, string description, View demo, string surfaceStyle, GridLength surfaceHeight)
    {
        var titleLabel = new Label { Text = title, Style = AppResources.Style("Title1") };
        SemanticProperties.SetHeadingLevel(titleLabel, SemanticHeadingLevel.Level1);

        var header = new VerticalStackLayout
        {
            Style = AppResources.Style("DemoHeader"),
            Children =
            {
                new Label { Text = eyebrow + " · C#", Style = AppResources.Style("Eyebrow") },
                titleLabel,
                new Label { Text = description, Style = AppResources.Style("Lead") }
            }
        };

        var surface = new Border
        {
            Style = AppResources.Style(surfaceStyle),
            Content = demo
        };

        var grid = new Grid
        {
            Style = AppResources.Style("DemoLayout"),
            RowDefinitions = { new RowDefinition(GridLength.Auto), new RowDefinition(surfaceHeight) }
        };
        grid.Add(header);
        grid.Add(surface, 0, 1);
        return grid;
    }
}
