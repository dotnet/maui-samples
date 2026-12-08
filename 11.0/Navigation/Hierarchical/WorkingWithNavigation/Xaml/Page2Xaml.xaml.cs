namespace WorkingWithNavigation;

public partial class Page2Xaml : ContentPage
{
    public Page2Xaml()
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