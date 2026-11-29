using CardViewDemo.Controls;

namespace CardViewDemo
{
    public class CardViewCodePage : ContentPage
    {
        public CardViewCodePage()
        {
            Title = "CardView in code";

            VerticalStackLayout cards = new VerticalStackLayout
            {
                Spacing = 12,
                Children =
                {
                    new CardView
                    {
                        CardTitle = "Slavko Vlasic",
                        CardDescription = "Lorem ipsum dolor sit amet, consectetur adipiscing elit. Nulla elit dolor, convallis non interdum.",
                        IconBackgroundColor = Colors.SlateGray,
                        IconImageSource = ImageSource.FromFile("user.png")
                    },
                    new CardView
                    {
                        CardTitle = "Carolina Pena",
                        CardDescription = "Phasellus eu convallis mi. In tempus augue eu dignissim fermentum. Morbi ut lacus vitae eros lacinia.",
                        IconBackgroundColor = Colors.SlateGray,
                        IconImageSource = ImageSource.FromFile("user.png")
                    },
                    new CardView
                    {
                        CardTitle = "Wade Blanks",
                        CardDescription = "Aliquam sagittis, odio lacinia fermentum dictum, mi erat scelerisque erat, quis aliquet arcu.",
                        IconBackgroundColor = Colors.SlateGray,
                        IconImageSource = ImageSource.FromFile("user.png")
                    },
                    new CardView
                    {
                        CardTitle = "Colette Quint",
                        CardDescription = "In pellentesque odio eget augue elementum lobortis. Sed augue massa, rhoncus eu nisi vitae, egestas.",
                        IconBackgroundColor = Colors.SlateGray,
                        IconImageSource = ImageSource.FromFile("user.png")
                    },
                }
            };

            // A softer border color in dark theme.
            foreach (CardView card in cards.Children)
            {
                card.SetAppThemeColor(CardView.BorderColorProperty, Colors.DarkGray, Colors.DimGray);
            }

            // The header uses styles from Resources/Styles/Styles.xaml.
            Label title = new Label { Text = "CardView in code", Style = AppStyle("Title1") };
            SemanticProperties.SetHeadingLevel(title, SemanticHeadingLevel.Level1);

            VerticalStackLayout header = new VerticalStackLayout
            {
                Style = AppStyle("DemoHeader"),
                Children =
                {
                    new Label { Text = "Create a custom control", Style = AppStyle("Eyebrow") },
                    title,
                    new Label { Text = "The same cards as CardView in XAML, created in C# by setting the properties of each CardView object.", Style = AppStyle("Lead") }
                }
            };

            Grid grid = new Grid
            {
                Style = AppStyle("DemoLayout"),
                RowDefinitions =
                {
                    new RowDefinition(GridLength.Auto),
                    new RowDefinition(GridLength.Auto)
                }
            };
            grid.Add(header, 0, 0);
            grid.Add(cards, 0, 1);

            Content = new ScrollView { Content = grid };
        }

        static Style AppStyle(string key) => (Style)Application.Current!.Resources[key];
    }
}
