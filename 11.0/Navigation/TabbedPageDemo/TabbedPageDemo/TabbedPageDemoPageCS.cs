using System.Globalization;
using Microsoft.Maui.Controls.Shapes;

namespace TabbedPageDemo;

// The C# equivalent of TabbedPageDemoPage.xaml.
public class TabbedPageDemoPageCS : TabbedPage
{
    public TabbedPageDemoPageCS()
    {
        var booleanConverter = new NonNullToBooleanConverter();

        ItemTemplate = new DataTemplate(() =>
        {
            var nameLabel = new Label { Style = AppResources.Style("Title1") };
            nameLabel.SetBinding(Label.TextProperty, "Name");
            SemanticProperties.SetHeadingLevel(nameLabel, SemanticHeadingLevel.Level1);

            var header = new VerticalStackLayout
            {
                Style = AppResources.Style("DemoHeader"),
                Children =
                {
                    new Label { Text = "TabbedPage · ItemTemplate", Style = AppResources.Style("Eyebrow") },
                    nameLabel,
                    new Label
                    {
                        Text = "Each tab is a ContentPage that the ItemTemplate creates for one monkey in ItemsSource.",
                        Style = AppResources.Style("Lead")
                    }
                }
            };

            var image = new Image
            {
                WidthRequest = 128,
                HeightRequest = 128,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center
            };
            image.SetBinding(Image.SourceProperty, "PhotoUrl");
            image.SetBinding(SemanticProperties.DescriptionProperty, "Name");

            // The image sits in a tinted circle.
            var circle = new Border
            {
                WidthRequest = 176,
                HeightRequest = 176,
                HorizontalOptions = LayoutOptions.Center,
                StrokeThickness = 0,
                StrokeShape = new RoundRectangle { CornerRadius = 88 },
                Content = image
            };
            circle.SetAppTheme<Brush>(VisualElement.BackgroundProperty,
                AppResources.Color("PrimaryContainerLight"), AppResources.Color("PrimaryContainerDark"));

            var imageSurface = new Border
            {
                Style = AppResources.Style("DemoSurface"),
                Content = circle
            };

            var subfamilyRow = CreateDividedRow("Subfamily", "Subfamily");
            subfamilyRow.SetBinding(VisualElement.IsVisibleProperty, new Binding("Subfamily", converter: booleanConverter));

            var tribeRow = CreateDividedRow("Tribe", "Tribe");
            tribeRow.SetBinding(VisualElement.IsVisibleProperty, new Binding("Tribe", converter: booleanConverter));

            var sectionHeader = new Label
            {
                Text = "Taxonomy",
                Style = AppResources.Style("SectionHeader"),
                Margin = new Thickness(0, 8, 0, 4)
            };
            SemanticProperties.SetHeadingLevel(sectionHeader, SemanticHeadingLevel.Level2);

            var taxonomyCard = new Border
            {
                Style = AppResources.Style("Card"),
                Padding = new Thickness(18, 8),
                Content = new VerticalStackLayout
                {
                    Children =
                    {
                        sectionHeader,
                        CreateRow("Family", "Family"),
                        subfamilyRow,
                        tribeRow,
                        CreateDividedRow("Genus", "Genus")
                    }
                }
            };

            var grid = new Grid
            {
                Style = AppResources.Style("DemoLayout"),
                Padding = new Thickness(20, 20, 20, 24),
                RowDefinitions =
                {
                    new RowDefinition(GridLength.Auto),
                    new RowDefinition(GridLength.Auto),
                    new RowDefinition(GridLength.Auto)
                }
            };
            grid.Add(header);
            grid.Add(imageSurface, 0, 1);
            grid.Add(taxonomyCard, 0, 2);

            var contentPage = new ContentPage
            {
                Content = new ScrollView { Content = grid }
            };
            contentPage.SetBinding(ContentPage.TitleProperty, "Name");
            contentPage.SetBinding(ContentPage.IconImageSourceProperty, new Binding(".", converter: new MonkeyIconConverter()));

            return contentPage;
        });

        ItemsSource = MonkeyDataModel.All;
    }

    // A "Family    Hominidae" row: the field name on the left and the bound value on the right.
    static Grid CreateRow(string name, string path)
    {
        var nameLabel = new Label
        {
            Text = name,
            Style = AppResources.Style("BodySecondary"),
            VerticalOptions = LayoutOptions.Center
        };

        var valueLabel = new Label
        {
            FontFamily = "InterSemiBold",
            FontSize = 17,
            HorizontalOptions = LayoutOptions.End
        };
        valueLabel.SetBinding(Label.TextProperty, path);

        var row = new Grid
        {
            Padding = new Thickness(0, 12),
            ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto) }
        };
        row.Add(nameLabel);
        row.Add(valueLabel, 1);
        return row;
    }

    // A row with a divider line above it.
    static VerticalStackLayout CreateDividedRow(string name, string path)
    {
        var divider = new BoxView { HeightRequest = 1 };
        divider.SetAppThemeColor(BoxView.ColorProperty, AppResources.Color("OutlineLight"), AppResources.Color("OutlineDark"));

        return new VerticalStackLayout { Children = { divider, CreateRow(name, path) } };
    }
}

public class MonkeyIconConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return "monkeyicon.png";
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return null;
    }
}
