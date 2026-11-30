namespace WorkingWithNavigation;

public class Page2 : ContentPage
{
    readonly NavigationStackView stackView = new();

    public Page2()
    {
        var nextPageButton = new Button { Text = "Next Page" };
        nextPageButton.Clicked += OnNextPageButtonClicked;

        var previousPageButton = new Button { Text = "Previous Page", Style = AppResources.Style("TonalButton") };
        previousPageButton.Clicked += OnPreviousPageButtonClicked;

        Title = "Page 2";
        Content = DemoChrome.Create(
            "NavigationPage · PushAsync · PopAsync",
            "Page 2",
            "Tap Next Page to push Page 3, or Previous Page to pop this page and return to Page 1.",
            new VerticalStackLayout
            {
                Spacing = 12,
                Children =
                {
                    nextPageButton,
                    previousPageButton
                }
            },
            stackView);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        stackView.Update(Navigation.NavigationStack);
    }

    async void OnNextPageButtonClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new Page3());
    }

    async void OnPreviousPageButtonClicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
