using System.Windows.Input;
using SafeAreaDemos.Models;
using SafeAreaDemos.Views;

namespace SafeAreaDemos;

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
        new("Edge to edge", "SafeAreaEdges=\"None\"", "Content extends behind the system bars, notch, and keyboard",
            MaterialIcons.Fullscreen, typeof(Example1EdgeToEdge)),
        new("Respect all safe areas", "SafeAreaEdges=\"All\"", "Content avoids the system bars, notch, and keyboard",
            MaterialIcons.VerifiedUser, typeof(Example2RespectAll)),
        new("Keyboard-aware layout", "SafeAreaEdges=\"SoftInput\"", "Content moves up when the keyboard appears",
            MaterialIcons.Keyboard, typeof(Example3KeyboardAware)),
        new("Platform default", "SafeAreaEdges=\"Default\"", "The default behavior for the control type",
            MaterialIcons.Smartphone, typeof(Example4Default)),
        new("Container", "SafeAreaEdges=\"Container\"", "Content avoids the system bars and notch, not the keyboard",
            MaterialIcons.CropFree, typeof(Example5Container)),
    ];

    public ICommand NavigateCommand { get; }
}
