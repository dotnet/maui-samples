namespace LongPressGesture.Views;

public partial class PressPositionPage : ContentPage
{
    public PressPositionPage()
    {
        InitializeComponent();
    }

    void OnLongPressed(object? sender, LongPressedEventArgs e)
    {
        // Position inside the window
        Point? windowPosition = e.GetPosition(null);

        // Position relative to an Image
        Point? relativeToImagePosition = e.GetPosition(image);

        // Position relative to the container view
        Point? relativeToContainerPosition = e.GetPosition((View)sender!);

        windowPositionLabel.Text = Format(windowPosition);
        imagePositionLabel.Text = Format(relativeToImagePosition);
        containerPositionLabel.Text = Format(relativeToContainerPosition);

        if (relativeToContainerPosition is Point point)
            MoveMarker(point);
    }

    // Centers the marker on a point in canvas coordinates.
    void MoveMarker(Point positionInCanvas)
    {
        marker.TranslationX = positionInCanvas.X - marker.WidthRequest / 2;
        marker.TranslationY = positionInCanvas.Y - marker.HeightRequest / 2;
        marker.IsVisible = true;
    }

    static string Format(Point? position) =>
        position.HasValue ? $"({position.Value.X:F0}, {position.Value.Y:F0})" : "unavailable";
}
