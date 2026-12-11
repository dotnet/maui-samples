namespace WorkingWithNavigation;

public class Page2a : ContentPage
{
    readonly NavigationStackView stackView = new();

    public Page2a()
    {
        var nextPageButton = new Button { Text = "Next Page" };
        nextPageButton.Clicked += OnNextPageButtonClicked;

        var previousPageButton = new Button { Text = "Previous Page", Style = AppResources.Style("TonalButton") };
        previousPageButton.Clicked += OnPreviousPageButtonClicked;

        Title = "Page 2a";
        Content = DemoChrome.Create(
            "NavigationPage · InsertPageBefore",
            "Page 2a",
            "Page 3 inserted this page into the stack with InsertPageBefore. Tap Next Page to push Page 3, or Previous Page to pop this page.",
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
        UpdateBackButtonAccessibilityLabel();
    }

    // The page before Page 2a is Page 2, or Page 1 after Page 3 removes Page 2, so the
    // back button's accessibility label is set from the navigation stack.
    void UpdateBackButtonAccessibilityLabel()
    {
        var stack = Navigation.NavigationStack;
        var index = stack.ToList().IndexOf(this);
        if (index > 0)
            NavigationPage.SetBackButtonAccessibilityLabel(this, $"Back to {stack[index - 1].Title}");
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
