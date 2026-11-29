using GraphicsViewDemos.Views;

namespace GraphicsViewDemos;

public partial class App : Application
{
    // The .NET purple that several drawables in the Drawables folder use.
    public static Color PrimaryColor { get; } = Color.FromArgb("#512BD4");

    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState activationState)
    {
        return new Window(new NavigationPage(new MainPage()));
    }
}
