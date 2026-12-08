namespace LoginNavigation;

// Building blocks shared by the C# pages, so they look like the XAML pages.
static class DemoChrome
{
    // A header that names the API, followed by the page's content.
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

    public static Label FieldLabel(string text, bool first = false) => new()
    {
        Text = text,
        Style = AppResources.Style("SectionHeader"),
        Margin = first ? Thickness.Zero : new Thickness(0, 8, 0, 0)
    };

    // An outlined callout with an icon.
    public static Border Hint(string glyph, Label label)
    {
        var icon = new Label { Text = glyph, Style = AppResources.Style("Icon"), FontSize = 20 };
        icon.SetAppThemeColor(Label.TextColorProperty,
            AppResources.Color("TextSecondaryLight"), AppResources.Color("TextSecondaryDark"));

        label.Style = AppResources.Style("HintLabel");
        label.VerticalOptions = LayoutOptions.Center;

        var grid = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Auto),
                new ColumnDefinition(GridLength.Star)
            },
            ColumnSpacing = 12
        };
        grid.Add(icon);
        grid.Add(label, 1, 0);

        return new Border { Style = AppResources.Style("Hint"), Content = grid };
    }
}
