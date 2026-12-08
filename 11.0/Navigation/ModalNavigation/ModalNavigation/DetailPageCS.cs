namespace ModalNavigation;

public class DetailPageCS : ContentPage
{
    public DetailPageCS()
    {
        var nameLabel = new Label();
        nameLabel.SetBinding(Label.TextProperty, "Name");

        var ageLabel = new Label
        {
            FontFamily = "InterSemiBold",
            HorizontalTextAlignment = TextAlignment.End,
            VerticalOptions = LayoutOptions.Center
        };
        ageLabel.SetBinding(Label.TextProperty, "Age");

        var occupationLabel = new Label
        {
            FontFamily = "InterSemiBold",
            HorizontalTextAlignment = TextAlignment.End,
            VerticalOptions = LayoutOptions.Center
        };
        occupationLabel.SetBinding(Label.TextProperty, "Occupation");

        var countryLabel = new Label
        {
            FontFamily = "InterSemiBold",
            HorizontalTextAlignment = TextAlignment.End,
            VerticalOptions = LayoutOptions.Center
        };
        countryLabel.SetBinding(Label.TextProperty, "Country");

        var dismissButton = new Button { Text = "Dismiss" };
        dismissButton.Clicked += OnDismissButtonClicked;

        var header = DemoChrome.Header(
            "Modal page · PopModalAsync",
            nameLabel,
            "This page sits on the modal stack. Tap Dismiss to pop it and return to the list.");
        var avatar = DemoChrome.Avatar(80, 28);
        avatar.HorizontalOptions = LayoutOptions.Start;
        avatar.Margin = new Thickness(0, 0, 0, 10);
        header.Insert(0, avatar);

        var detailsGrid = new Grid
        {
            RowDefinitions =
            {
                new RowDefinition { Height = 52 },
                new RowDefinition { Height = 1 },
                new RowDefinition { Height = 52 },
                new RowDefinition { Height = 1 },
                new RowDefinition { Height = 52 }
            },
            ColumnDefinitions =
            {
                new ColumnDefinition { Width = GridLength.Auto },
                new ColumnDefinition { Width = GridLength.Star }
            },
            ColumnSpacing = 16
        };

        detailsGrid.Add(KeyLabel("Age"), 0, 0);
        detailsGrid.Add(ageLabel, 1, 0);
        AddDivider(detailsGrid, 1);

        detailsGrid.Add(KeyLabel("Occupation"), 0, 2);
        detailsGrid.Add(occupationLabel, 1, 2);
        AddDivider(detailsGrid, 3);

        detailsGrid.Add(KeyLabel("Country"), 0, 4);
        detailsGrid.Add(countryLabel, 1, 4);

        var grid = new Grid
        {
            Style = AppResources.Style("DemoLayout"),
            Padding = new Thickness(20, 16, 20, 24),
            RowDefinitions =
            {
                new RowDefinition { Height = GridLength.Auto },
                new RowDefinition { Height = GridLength.Auto },
                new RowDefinition { Height = GridLength.Star },
                new RowDefinition { Height = GridLength.Auto }
            }
        };
        grid.Add(header, 0, 0);
        grid.Add(new Border
        {
            Style = AppResources.Style("DemoSurface"),
            Padding = new Thickness(20, 4),
            Content = detailsGrid
        }, 0, 1);
        grid.Add(dismissButton, 0, 3);

        SafeAreaEdges = SafeAreaEdges.Container;
        Content = grid;
    }

    static Label KeyLabel(string text) => new()
    {
        Text = text,
        Style = AppResources.Style("BodySecondary"),
        LineHeight = 1,
        VerticalOptions = LayoutOptions.Center
    };

    static void AddDivider(Grid grid, int row)
    {
        var divider = DemoChrome.Divider();
        grid.Add(divider, 0, row);
        Grid.SetColumnSpan(divider, 2);
    }

    async void OnDismissButtonClicked(object? sender, EventArgs args)
    {
        await Navigation.PopModalAsync();
    }
}
