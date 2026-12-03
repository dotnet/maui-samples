using LongPressGesture.ViewModels;

namespace LongPressGesture.Views;

public partial class TapAndLongPressPage : ContentPage
{
    public TapAndLongPressPage()
    {
        InitializeComponent();
        BindingContext = new LongPressViewModel();
    }

    async void OnImageTapped(object? sender, TappedEventArgs e)
    {
        await DisplayAlertAsync("Tap Detected", "You tapped the .NET bot!", "OK");
    }

    void OnImageLongPressed(object? sender, LongPressedEventArgs e)
    {
        if (BindingContext is LongPressViewModel vm)
        {
            var position = e.GetPosition(sender as Element);
            vm.ImageStatus = position.HasValue
                ? $"✅ Long pressed at ({position.Value.X:F0}, {position.Value.Y:F0})"
                : "✅ Long press detected!";
        }
    }
}
