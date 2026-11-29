namespace PassingData;

public class SecondPageCS : ContentPage
{
    public SecondPageCS()
    {
        var initialsLabel = new Label { Style = AppResources.Style("AvatarLabel") };
        initialsLabel.SetBinding(Label.TextProperty, "Initials");

        var nameLabel = new Label { Style = AppResources.Style("Title2") };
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

        var navigateButton = new Button { Text = "Previous Page", Style = AppResources.Style("TonalButton") };
        navigateButton.Clicked += OnNavigateButtonClicked;

        var nameGrid = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition { Width = GridLength.Auto },
                new ColumnDefinition { Width = GridLength.Star }
            },
            ColumnSpacing = 14
        };
        nameGrid.Add(new Border { Style = AppResources.Style("Avatar"), Content = initialsLabel });
        nameGrid.Add(new VerticalStackLayout
        {
            Spacing = 2,
            VerticalOptions = LayoutOptions.Center,
            Children =
            {
                new Label { Text = "Name", Style = AppResources.Style("Caption") },
                nameLabel
            }
        }, 1, 0);

        var grid = new Grid
        {
            RowDefinitions =
            {
                new RowDefinition { Height = 44 },
                new RowDefinition { Height = 1 },
                new RowDefinition { Height = 44 },
                new RowDefinition { Height = 1 },
                new RowDefinition { Height = 44 }
            },
            ColumnDefinitions =
            {
                new ColumnDefinition { Width = GridLength.Auto },
                new ColumnDefinition { Width = GridLength.Star }
            },
            ColumnSpacing = 16
        };

        grid.Add(KeyLabel("Age"), 0, 0);
        grid.Add(ageLabel, 1, 0);
        AddDivider(grid, 1);

        grid.Add(KeyLabel("Occupation"), 0, 2);
        grid.Add(occupationLabel, 1, 2);
        AddDivider(grid, 3);

        grid.Add(KeyLabel("Country"), 0, 4);
        grid.Add(countryLabel, 1, 4);

        Title = "Second Page";
        Content = DemoChrome.Create(
            "Pass data · BindingContext",
            "Second Page",
            "Main Page set this page's BindingContext to a Contact before pushing it. The labels below bind to its properties.",
            new Border
            {
                Style = AppResources.Style("DemoSurface"),
                Content = new VerticalStackLayout
                {
                    Spacing = 16,
                    Children =
                    {
                        DemoChrome.Source(MaterialIcons.DataObject, "Passed as BindingContext", "secondPage.BindingContext = contact"),
                        DemoChrome.Divider(),
                        nameGrid,
                        grid
                    }
                }
            },
            navigateButton);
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

    async void OnNavigateButtonClicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
