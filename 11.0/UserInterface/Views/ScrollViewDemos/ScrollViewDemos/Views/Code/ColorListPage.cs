namespace ScrollViewDemos.Views.Code
{
    public class ColorListPage : ContentPage
    {
        public ColorListPage()
        {
            DataTemplate dataTemplate = new DataTemplate(() =>
            {
                BoxView boxView = new BoxView
                {
                    HeightRequest = 32,
                    WidthRequest = 32,
                    VerticalOptions = LayoutOptions.Center
                };
                boxView.SetBinding(BoxView.ColorProperty, static (NamedColor nc) => nc.Color);

                Label label = new Label
                {
                    FontSize = 24,
                    VerticalOptions = LayoutOptions.Center
                };
                label.SetBinding(Label.TextProperty, static (NamedColor nc) => nc.FriendlyName);

                Grid row = new Grid
                {
                    ColumnSpacing = 14,
                    Padding = new Thickness(0, 6),
                    ColumnDefinitions =
                    {
                        new ColumnDefinition(GridLength.Auto),
                        new ColumnDefinition(GridLength.Star)
                    }
                };
                row.Add(new Border { Style = AppStyle("Swatch"), Content = boxView }, 0, 0);
                row.Add(label, 1, 0);

                return row;
            });

            VerticalStackLayout stackLayout = new VerticalStackLayout { Padding = new Thickness(16, 8) };
            BindableLayout.SetItemsSource(stackLayout, NamedColor.All);
            BindableLayout.SetItemTemplate(stackLayout, dataTemplate);

            // The header, hint, and list surface use styles from Resources/Styles/Styles.xaml.
            Label title = new Label { Text = "Color list in code", Style = AppStyle("Title1") };
            SemanticProperties.SetHeadingLevel(title, SemanticHeadingLevel.Level1);

            VerticalStackLayout header = new VerticalStackLayout
            {
                Style = AppStyle("DemoHeader"),
                Children =
                {
                    new Label { Text = "ScrollView as the root layout", Style = AppStyle("Eyebrow") },
                    title,
                    new Label { Text = "The same page as Color list in XAML, built in C#. The ScrollView is the page's content, so the whole page scrolls.", Style = AppStyle("Lead") }
                }
            };

            Border hint = new Border
            {
                Style = AppStyle("Hint"),
                Content = new Label { Text = "Scroll the page to see more colors.", Style = AppStyle("HintLabel") }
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
            grid.Add(hint, 0, 1);
            grid.Add(new Border { Style = AppStyle("ListSurface"), Content = stackLayout }, 0, 2);

            // The ScrollView is the root layout: the whole page scrolls.
            ScrollView scrollView = new ScrollView
            {
                Content = grid
            };

            Title = "Color list in code";
            Content = scrollView;
        }

        static Style AppStyle(string key) => (Style)Application.Current!.Resources[key];
    }
}
