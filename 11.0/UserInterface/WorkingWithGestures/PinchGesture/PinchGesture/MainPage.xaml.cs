using PinchGesture.Models;

namespace PinchGesture;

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
        new("Pinch to zoom", "PinchGestureRecognizer in a custom ContentView", MaterialIcons.Pinch,
            typeof(HomePage), typeof(HomePageCS)),
    ];

    public ICommand NavigateCommand { get; }
}
