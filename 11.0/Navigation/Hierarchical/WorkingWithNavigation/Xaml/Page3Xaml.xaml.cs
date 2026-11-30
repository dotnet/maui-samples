namespace WorkingWithNavigation;

public partial class Page3Xaml : ContentPage
{
    public Page3Xaml()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        stackView.Update(Navigation.NavigationStack);
    }

    async void OnPreviousPageButtonClicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    async void OnRootPageButtonClicked(object? sender, EventArgs e)
    {
        await Navigation.PopToRootAsync();
    }

    void OnInsertPageButtonClicked(object? sender, EventArgs e)
    {
        var page2a = Navigation.NavigationStack.FirstOrDefault(p => p.Title == "Page 2a");
        if (page2a == null) 
        {
            Navigation.InsertPageBefore(new Page2aXaml(), this);
            stackView.Update(Navigation.NavigationStack);
        }
    }

    void OnRemovePageButtonClicked(object? sender, EventArgs e)
    {
        var page2 = Navigation.NavigationStack.FirstOrDefault(p => p.Title == "Page 2");
        if (page2 != null) 
        {
            Navigation.RemovePage(page2);
            stackView.Update(Navigation.NavigationStack);
        }
    }
}