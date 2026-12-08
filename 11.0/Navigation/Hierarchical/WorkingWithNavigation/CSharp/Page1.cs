namespace WorkingWithNavigation;

public class Page1 : ContentPage
{
    readonly NavigationStackView stackView = new();

    public Page1()
    {
        var nextPageButton = new Button { Text = "Next Page" };
        nextPageButton.Clicked += OnNextPageButtonClicked;

        Title = "Page 1";
        Content = DemoChrome.Create(
            "NavigationPage · PushAsync",
            "Page 1",
            "This is the root page of the NavigationPage. Tap Next Page to push Page 2 onto the navigation stack.",
            nextPageButton,
            stackView);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        stackView.Update(Navigation.NavigationStack);
    }

    async void OnNextPageButtonClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new Page2());
    }
}
