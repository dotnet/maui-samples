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