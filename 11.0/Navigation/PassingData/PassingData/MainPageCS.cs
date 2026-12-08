namespace PassingData;

public class MainPageCS : ContentPage
{
    public MainPageCS(string date)
    {
        var navigateButton = new Button { Text = "Next Page" };
        navigateButton.Clicked += OnNavigateButtonClicked;

        Title = "Main Page";
        Content = DemoChrome.Create(
            "Pass data · Page constructor",
            "Main Page",
            "The app passed the launch time to this page's constructor. Tap Next Page to pass a contact to the next page as its BindingContext.",
            new Border
            {
                Style = AppResources.Style("DemoSurface"),
                Content = new VerticalStackLayout
                {
                    Spacing = 16,
                    Children =
                    {
                        DemoChrome.Source(MaterialIcons.Schedule, "Passed to the constructor", "new MainPageCS(string date)"),
                        DemoChrome.Divider(),
                        new VerticalStackLayout
                        {
                            Spacing = 4,
                            Children =
                            {
                                new Label { Text = "Date", Style = AppResources.Style("Caption") },
                                new Label { Text = date, FontFamily = "InterSemiBold", FontSize = 22 }
                            }
                        }
                    }
                }
            },
            navigateButton);
    }

    async void OnNavigateButtonClicked(object? sender, EventArgs e)
    {
        var contact = new Contact 
        {
            Name = "Jane Doe",
            Age = 30,
            Occupation = "Developer",
            Country = "USA"
        };

        var secondPage = new SecondPageCS();
        secondPage.BindingContext = contact;
        await Navigation.PushAsync(secondPage);
    }
}
