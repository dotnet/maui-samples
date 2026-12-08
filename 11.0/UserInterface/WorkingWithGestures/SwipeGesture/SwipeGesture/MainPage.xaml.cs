using System.Windows.Input;
using SwipeGesture.Models;

namespace SwipeGesture;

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
        new("Swipe events", "SwipeGestureRecognizer with a Swiped event handler", MaterialIcons.Swipe,
            typeof(SwipePage), typeof(SwipePageCS)),
        new("Swipe commands", "SwipeGestureRecognizer bound to an ICommand", MaterialIcons.Bolt,
            typeof(SwipeCommandPage), typeof(SwipeCommandPageCS)),
        new("Swipe container", "SwipeGestureRecognizer in a custom ContentView", MaterialIcons.CropFree,
            typeof(SwipeContainerPage), typeof(SwipeContainerPageCS)),
    ];

    public ICommand NavigateCommand { get; }
}
