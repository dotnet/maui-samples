using AndroidSpecific = Microsoft.Maui.Controls.PlatformConfiguration.AndroidSpecific;

namespace PanGesture;

public partial class App : Application
{
    public static double ScreenWidth;
    public static double ScreenHeight;

    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        // One tab for the XAML version of the page and one for the C# version.
        var tabbedPage = new TabbedPage
        {
            Children = { new HomePage(), new HomePageCS() }
        };

        // On Android, a horizontal pan would otherwise switch tabs instead of moving the image.
        AndroidSpecific.TabbedPage.SetIsSwipePagingEnabled(tabbedPage, false);

        return new Window(tabbedPage);
    }
}
