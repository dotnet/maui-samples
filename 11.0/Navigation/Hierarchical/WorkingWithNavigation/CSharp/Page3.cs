namespace WorkingWithNavigation;

public class Page3 : ContentPage
{
    readonly NavigationStackView stackView = new();

    public Page3()
    {
        var previousPageButton = new Button { Text = "Previous Page", Style = AppResources.Style("TonalButton") };
        previousPageButton.Clicked += OnPreviousPageButtonClicked;

        var rootPageButton = new Button { Text = "Return to Root Page", Style = AppResources.Style("TonalButton") };
        rootPageButton.Clicked += OnRootPageButtonClicked;

        var insertPageButton = new Button { Text = "Insert Page 2a Before Page 3" };
        insertPageButton.Clicked += OnInsertPageButtonClicked;

        var removePageButton = new Button { Text = "Remove Page 2" };
        removePageButton.Clicked += OnRemovePageButtonClicked;

        var changeStackHeader = DemoChrome.SectionHeader("Change the stack");
        changeStackHeader.Margin = new Thickness(0, 8, 0, 0);

        Title = "Page 3";
        Content = DemoChrome.Create(
            "NavigationPage · Manipulate the stack",
            "Page 3",
            "Pop back with PopAsync or PopToRootAsync, or change the pages below this one with InsertPageBefore and RemovePage.",
            new VerticalStackLayout
            {
                Spacing = 12,
                Children =
                {
                    DemoChrome.SectionHeader("Pop"),
                    previousPageButton,
                    rootPageButton,
                    changeStackHeader,
                    insertPageButton,
                    removePageButton
                }
            },
            stackView);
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
            Navigation.InsertPageBefore(new Page2a(), this);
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
