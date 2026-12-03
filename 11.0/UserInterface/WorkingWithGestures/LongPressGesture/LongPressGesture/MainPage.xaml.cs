using System.Windows.Input;
using LongPressGesture.Models;
using LongPressGesture.Views;

namespace LongPressGesture;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();

        NavigateCommand = new Command<Type>(async pageType =>
        {
            var page = (Page)Activator.CreateInstance(pageType)!;
            await Navigation.PushAsync(page);
        });

        BindingContext = this;
    }

    public IReadOnlyList<DemoInfo> Demos { get; } =
    [
        new("Press and hold", "Command, LongPressed and LongPressing on a BoxView",
            MaterialIcons.TouchApp, typeof(PressAndHoldPage)),
        new("Press duration", "MinimumPressDuration and LongPressedEventArgs.Parameter",
            MaterialIcons.Timer, typeof(PressDurationPage)),
        new("Gesture state", "The LongPressing event and the State property",
            MaterialIcons.Timeline, typeof(GestureStatePage)),
        new("Press position", "GetPosition relative to the window and to views",
            MaterialIcons.MyLocation, typeof(PressPositionPage)),
        new("Tap and long press", "TapGestureRecognizer and LongPressGestureRecognizer on one Image",
            MaterialIcons.Image, typeof(TapAndLongPressPage)),
        new("Two fingers", "NumberOfTouchesRequired on iOS and Mac Catalyst",
            MaterialIcons.FrontHand, typeof(TwoFingerPage)),
    ];

    public ICommand NavigateCommand { get; }
}
