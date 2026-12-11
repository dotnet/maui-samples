namespace WorkingWithNavigation;

public partial class Page2aXaml : ContentPage
{
    public Page2aXaml()
    {
        InitializeComponent();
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
        await Navigation.PushAsync(new Page3Xaml());
    }

    async void OnPreviousPageButtonClicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}