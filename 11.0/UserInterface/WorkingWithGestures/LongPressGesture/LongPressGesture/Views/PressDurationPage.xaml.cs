namespace LongPressGesture.Views;

public partial class PressDurationPage : ContentPage
{
    public PressDurationPage()
    {
        InitializeComponent();
    }

    void OnLongPressed(object? sender, LongPressedEventArgs e)
    {
        // Light up the tile that was pressed. e.Parameter is its CommandParameter.
        foreach (var tile in new[] { QuickTile, DefaultTile, SlowTile })
        {
            VisualStateManager.GoToState(tile, tile == sender ? "Recognized" : "Idle");
        }

        ResultLabel.Text = $"Recognized the {e.Parameter} press";
    }
}
