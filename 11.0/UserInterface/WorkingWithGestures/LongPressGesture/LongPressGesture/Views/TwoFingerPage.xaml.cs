namespace LongPressGesture.Views;

public partial class TwoFingerPage : ContentPage
{
    public TwoFingerPage()
    {
        InitializeComponent();

        // The two-finger long press is iOS/Mac Catalyst only
        if (DeviceInfo.Platform == DevicePlatform.Android ||
            DeviceInfo.Platform == DevicePlatform.WinUI)
        {
            MultiTouchSection.IsVisible = false;
            UnsupportedSection.IsVisible = true;
        }
    }

    void OnMultiTouchLongPressed(object? sender, LongPressedEventArgs e)
    {
        MultiTouchStatus.Text = "Two-finger long press detected!";
        MultiTouchBox.Color = AppResources.Color("Orange");
    }
}
