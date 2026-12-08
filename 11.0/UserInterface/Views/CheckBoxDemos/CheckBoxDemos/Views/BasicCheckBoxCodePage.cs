namespace CheckBoxDemos
{
    public class BasicCheckBoxCodePage : ContentPage
    {
        public BasicCheckBoxCodePage()
        {
            Label label = new Label
            {
                FontSize = 18,
                LineHeight = 1.25,
                Text = "Lorem ipsum dolor sit amet, elit rutrum, enim hendrerit augue vitae praesent sed non, lorem aenean quis praesent pede."
            };

            CheckBox italicCheckBox = new CheckBox { VerticalOptions = LayoutOptions.Center };
            SemanticProperties.SetDescription(italicCheckBox, "Italic");
            italicCheckBox.CheckedChanged += (sender, e) =>
            {
                if (e.Value)
                {
                    label.FontAttributes |= FontAttributes.Italic;
                }
                else
                {
                    label.FontAttributes &= ~FontAttributes.Italic;
                }
            };

            CheckBox boldCheckBox = new CheckBox { VerticalOptions = LayoutOptions.Center };
            boldCheckBox.SetAppThemeColor(CheckBox.ColorProperty, Colors.Crimson, Colors.LightCoral);
            SemanticProperties.SetDescription(boldCheckBox, "Bold");
            boldCheckBox.CheckedChanged += (sender, e) =>
            {
                if (e.Value)
                {
                    label.FontAttributes |= FontAttributes.Bold;
                }
                else
                {
                    label.FontAttributes &= ~FontAttributes.Bold;
                }
            };

            CheckBox underlineCheckBox = new CheckBox { VerticalOptions = LayoutOptions.Center };
            underlineCheckBox.SetAppThemeColor(CheckBox.ColorProperty, Colors.SeaGreen, Colors.MediumSeaGreen);
            SemanticProperties.SetDescription(underlineCheckBox, "Underline");
            underlineCheckBox.CheckedChanged += (sender, e) =>
            {
                if (e.Value)
                {
                    label.TextDecorations |= TextDecorations.Underline;
                }
                else
                {
                    label.TextDecorations &= ~TextDecorations.Underline;
                }
            };

            CheckBox strikethroughCheckBox = new CheckBox { VerticalOptions = LayoutOptions.Center };
            strikethroughCheckBox.SetAppThemeColor(CheckBox.ColorProperty, Colors.RoyalBlue, Colors.CornflowerBlue);
            SemanticProperties.SetDescription(strikethroughCheckBox, "Strikethrough");
            strikethroughCheckBox.CheckedChanged += (sender, e) =>
            {
                if (e.Value)
                {
                    label.TextDecorations |= TextDecorations.Strikethrough;
                }
                else
                {
                    label.TextDecorations &= ~TextDecorations.Strikethrough;
                }
            };

            Grid options = new Grid
            {
                ColumnDefinitions =
                {
                    new ColumnDefinition(GridLength.Auto),
                    new ColumnDefinition(GridLength.Star),
                    new ColumnDefinition(GridLength.Auto),
                    new ColumnDefinition(GridLength.Star)
                },
                RowDefinitions =
                {
                    new RowDefinition(GridLength.Auto),
                    new RowDefinition(GridLength.Auto)
                }
            };
            options.Add(italicCheckBox, 0, 0);
            options.Add(new Label { Text = "Italic", FontAttributes = FontAttributes.Italic, VerticalOptions = LayoutOptions.Center }, 1, 0);
            options.Add(boldCheckBox, 2, 0);
            options.Add(new Label { Text = "Bold", FontAttributes = FontAttributes.Bold, VerticalOptions = LayoutOptions.Center }, 3, 0);
            options.Add(underlineCheckBox, 0, 1);
            options.Add(new Label { Text = "Underline", TextDecorations = TextDecorations.Underline, VerticalOptions = LayoutOptions.Center }, 1, 1);
            options.Add(strikethroughCheckBox, 2, 1);
            options.Add(new Label { Text = "Strikethrough", TextDecorations = TextDecorations.Strikethrough, VerticalOptions = LayoutOptions.Center }, 3, 1);

            // The header and cards use styles from Resources/Styles/Styles.xaml.
            Label title = new Label { Text = "CheckBox in code", Style = AppStyle("Title1") };
            SemanticProperties.SetHeadingLevel(title, SemanticHeadingLevel.Level1);

            VerticalStackLayout header = new VerticalStackLayout
            {
                Style = AppStyle("DemoHeader"),
                Children =
                {
                    new Label { Text = "Event handlers", Style = AppStyle("Eyebrow") },
                    title,
                    new Label { Text = "The same page as CheckBox in XAML, built in C#. Each CheckedChanged handler adds or removes a font attribute or text decoration.", Style = AppStyle("Lead") }
                }
            };

            Label previewHeader = new Label { Text = "Preview", Style = AppStyle("SectionHeader") };
            SemanticProperties.SetHeadingLevel(previewHeader, SemanticHeadingLevel.Level2);

            Border optionsSurface = new Border { Style = AppStyle("DemoSurface"), Padding = new Thickness(12, 8), Content = options };

            Border previewCard = new Border
            {
                Style = AppStyle("Card"),
                Padding = new Thickness(20, 16, 20, 20),
                Content = new VerticalStackLayout
                {
                    Spacing = 10,
                    Children =
                    {
                        previewHeader,
                        label
                    }
                }
            };

            Grid grid = new Grid
            {
                Style = AppStyle("DemoLayout"),
                RowDefinitions =
                {
                    new RowDefinition(GridLength.Auto),
                    new RowDefinition(GridLength.Auto),
                    new RowDefinition(GridLength.Auto)
                }
            };
            grid.Add(header, 0, 0);
            grid.Add(optionsSurface, 0, 1);
            grid.Add(previewCard, 0, 2);

            Title = "CheckBox in code";
            Content = new ScrollView { Content = grid };
        }

        static Style AppStyle(string key) => (Style)Application.Current!.Resources[key];
    }
}
