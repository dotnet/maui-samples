using GraphicsViewDemos.Views;

namespace GraphicsViewDemos;

public partial class App : Application
{
    // Colors used by the drawables in the Drawables folder.
    public static Color PrimaryColor { get; } = Color.FromArgb("#512BD4");
    public static Color SecondaryColor { get; } = Color.FromArgb("#DFD8F7");

    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState activationState)
    {
        return new Window(new NavigationPage(new MainPage()));
    }
}
