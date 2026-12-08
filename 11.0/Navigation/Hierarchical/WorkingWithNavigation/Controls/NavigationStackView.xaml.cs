namespace WorkingWithNavigation;

public record StackEntry(int Position, string Title, string Role, bool IsCurrent);

public partial class NavigationStackView : ContentView
{
    public NavigationStackView()
    {
        InitializeComponent();
    }

    // Call this whenever the stack changes, for example from OnAppearing
    // and after InsertPageBefore or RemovePage.
    public void Update(IReadOnlyList<Page> stack)
    {
        var entries = stack
            .Select((page, index) => new StackEntry(
                index + 1,
                page.Title ?? string.Empty,
                index == stack.Count - 1 ? "Current page" : index == 0 ? "Root page" : string.Empty,
                index == stack.Count - 1))
            .Reverse()
            .ToList();

        BindableLayout.SetItemsSource(pagesLayout, entries);
        countLabel.Text = stack.Count == 1 ? "1 page" : $"{stack.Count} pages";
    }
}
