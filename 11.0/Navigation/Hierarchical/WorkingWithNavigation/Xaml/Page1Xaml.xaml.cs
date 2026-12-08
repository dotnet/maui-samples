namespace WorkingWithNavigation;

public partial class Page1Xaml : ContentPage
{
    public Page1Xaml()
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
        await Navigation.PushAsync(new Page2Xaml());
    }
}