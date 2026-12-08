using LongPressGesture.ViewModels;

namespace LongPressGesture.Views;

public partial class PressAndHoldPage : ContentPage
{
    public PressAndHoldPage()
    {
        InitializeComponent();
        BindingContext = new LongPressViewModel();
    }

    void OnBoxTapped(object? sender, TappedEventArgs e)
    {
        if (BindingContext is LongPressViewModel vm)
        {
            vm.OnBoxTapped();
        }
    }

    // <docregion_longpressed_handler>
    void OnLongPressed(object? sender, LongPressedEventArgs e)
    {
        if (BindingContext is LongPressViewModel vm)
        {
            var position = e.GetPosition(InteractiveBox);
            vm.PositionText = position.HasValue
                ? $"Position: ({position.Value.X:F0}, {position.Value.Y:F0})"
                : "Position: unavailable";
        }
    }
    // </docregion_longpressed_handler>

    // <docregion_longpressing_handler>
    void OnLongPressing(object? sender, LongPressingEventArgs e)
    {
        if (BindingContext is LongPressViewModel vm)
        {
            vm.LongPressState = e.Status switch
            {
                GestureStatus.Started => "Status: Started — hold steady...",
                GestureStatus.Running => "Status: Running — still holding...",
                GestureStatus.Completed => "Status: Completed — gesture complete!",
                GestureStatus.Canceled => "Status: Canceled — gesture aborted",
                _ => $"Status: {e.Status}"
            };

            var position = e.GetPosition(InteractiveBox);
            if (position.HasValue)
                vm.PositionText = $"Position: ({position.Value.X:F0}, {position.Value.Y:F0})";
        }
    }
    // </docregion_longpressing_handler>
}
