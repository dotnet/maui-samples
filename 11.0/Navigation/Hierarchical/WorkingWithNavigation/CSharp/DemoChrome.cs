namespace WorkingWithNavigation;

// The page chrome shared by the C# pages: a header that names the API, a surface with the
// page's buttons, and the navigation stack. The XAML pages declare the same layout in markup.
static class DemoChrome
{
    public static View Create(string eyebrow, string title, string description, View content, NavigationStackView stackView)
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
            Style = AppResources.Style("DemoSurface"),
            Content = content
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
        grid.Add(stackView, 0, 2);

        return new ScrollView { Content = grid };
    }

    public static Label SectionHeader(string text)
    {
        var label = new Label { Text = text, Style = AppResources.Style("SectionHeader") };
        SemanticProperties.SetHeadingLevel(label, SemanticHeadingLevel.Level2);
        return label;
    }
}
