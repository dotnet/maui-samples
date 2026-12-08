namespace WorkingWithFonts;

public class FontPageCs : ContentPage
{
    public FontPageCs()
    {
        Title = "Fonts";

        var label = new Label
        {
            Text = "Hello, .NET MAUI!",
            FontFamily = "Lobster"
        };

        // Platform-specific font size
        var platform = DeviceInfo.Platform;
        if (platform == DevicePlatform.iOS)
            label.FontSize = 24;
        else if (platform == DevicePlatform.Android)
            label.FontSize = (double)18;
        else
            label.FontSize = 32;

        var labelBold = new Label
        {
            Text = "Bold",
            FontSize = 14,
            FontAttributes = FontAttributes.Bold
        };
        var labelItalic = new Label
        {
            Text = "Italic",
            FontSize = 14,
            FontAttributes = FontAttributes.Italic
        };
        var labelBoldItalic = new Label
        {
            Text = "BoldItalic",
            FontSize = 14,
            FontAttributes = FontAttributes.Bold | FontAttributes.Italic
        };

        // Span formatting support
        var labelFormatted = new Label();
        var fs = new FormattedString();
        var redSpan = new Span { Text = "Red, ", FontSize = 20, FontAttributes = FontAttributes.Italic };
        redSpan.SetAppThemeColor(Span.TextColorProperty, AppResources.Color("DeepRose"), AppResources.Color("Rose"));
        fs.Spans.Add(redSpan);
        fs.Spans.Add(new Span { Text = " blue, ", TextColor = AppResources.Color("Blue"), FontSize = 32 });
        var greenSpan = new Span { Text = " and green!", FontSize = 12 };
        greenSpan.SetAppThemeColor(Span.TextColorProperty, AppResources.Color("DeepGreen"), AppResources.Color("Green"));
        fs.Spans.Add(greenSpan);
        labelFormatted.FormattedText = fs;

        var grid = new Grid
        {
            RowDefinitions =
            {
                new RowDefinition(GridLength.Auto),
                new RowDefinition(GridLength.Auto),
                new RowDefinition(GridLength.Auto),
                new RowDefinition(GridLength.Auto),
                new RowDefinition(GridLength.Auto)
            },
            RowSpacing = 8,
            VerticalOptions = LayoutOptions.Center,
            HorizontalOptions = LayoutOptions.Start
        };

        // The demo labels use the platform's default font (see Styles.xaml).
        grid.Resources.Add(AppResources.Style("PlatformFontLabel"));

        grid.Add(label, 0, 0);
        grid.Add(labelBold, 0, 1);
        grid.Add(labelItalic, 0, 2);
        grid.Add(labelBoldItalic, 0, 3);
        grid.Add(labelFormatted, 0, 4);

        Content = DemoChrome.Create(
            "Fonts",
            "FontFamily uses the bundled Lobster font, at a FontSize chosen per platform. FontAttributes and Spans in a FormattedString style the rest.",
            grid,
            "Lobster-Regular.ttf is registered in MauiProgram.cs with the alias \"Lobster\". The other labels use the platform's default font.");
    }
}

