namespace PassingData;

// The page chrome shared by the C# pages: a header that names the API, followed by the page's
// content. The XAML pages declare the same layout in markup.
static class DemoChrome
{
    public static View Create(string eyebrow, string title, string description, params View[] content)
    {
        var titleLabel = new Label { Text = title, Style = AppResources.Style("Title1") };
        SemanticProperties.SetHeadingLevel(titleLabel, SemanticHeadingLevel.Level1);

        var grid = new Grid { Style = AppResources.Style("DemoLayout") };
        grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        grid.Add(new VerticalStackLayout
        {
            Style = AppResources.Style("DemoHeader"),
            Children =
            {
                new Label { Text = eyebrow, Style = AppResources.Style("Eyebrow") },
                titleLabel,
                new Label { Text = description, Style = AppResources.Style("Lead") }
            }
        });

        foreach (var view in content)
        {
            grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            grid.Add(view, 0, grid.RowDefinitions.Count - 1);
        }

        return new ScrollView { Content = grid };
    }

    // An icon, a title, and a code snippet that say how the data reached the page.
    public static View Source(string glyph, string title, string code)
    {
        var grid = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Auto),
                new ColumnDefinition(GridLength.Star)
            },
            RowDefinitions =
            {
                new RowDefinition(GridLength.Auto),
                new RowDefinition(GridLength.Auto)
            },
            ColumnSpacing = 14,
            RowSpacing = 12
        };

        var tile = new Border
        {
            Style = AppResources.Style("IconTile"),
            Content = new Label { Text = glyph, Style = AppResources.Style("Icon") }
        };
        tile.SetAppTheme<Brush>(Border.BackgroundProperty,
            new SolidColorBrush(AppResources.Color("PrimaryContainerLight")),
            new SolidColorBrush(AppResources.Color("PrimaryContainerDark")));
        ((Label)tile.Content).SetAppThemeColor(Label.TextColorProperty,
            AppResources.Color("OnPrimaryContainerLight"), AppResources.Color("OnPrimaryContainerDark"));

        grid.Add(tile);
        grid.Add(new Label { Text = title, Style = AppResources.Style("Headline"), VerticalOptions = LayoutOptions.Center }, 1, 0);

        var codeChip = new Border
        {
            Style = AppResources.Style("CodeChip"),
            Content = new Label { Text = code, Style = AppResources.Style("CodeLabel") }
        };
        grid.Add(codeChip, 0, 1);
        Grid.SetColumnSpan(codeChip, 2);
        return grid;
    }

    public static BoxView Divider() => new() { Style = AppResources.Style("Divider") };
}
