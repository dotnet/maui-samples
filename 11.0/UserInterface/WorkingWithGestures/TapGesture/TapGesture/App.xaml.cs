using AndroidSpecific = Microsoft.Maui.Controls.PlatformConfiguration.AndroidSpecific;

namespace TapGesture;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var tabs = new TabbedPage
        {
            Title = "Tap Gesture Demo"
        };

        // Show the tabs at the bottom on Android too, like on iOS
        AndroidSpecific.TabbedPage.SetToolbarPlacement(tabs, AndroidSpecific.ToolbarPlacement.Bottom);

        // demonstrates an Image tap (and changing the image)
        tabs.Children.Add(new TapInsideImage
        {
            Title = "Image tap",
            IconImageSource = TabIcon(MaterialIcons.Image)
        });

        // demonstrates adding GestureRecognizer to a Border
        tabs.Children.Add(new TapInsideFrame
        {
            Title = "Border tap",
            IconImageSource = TabIcon(MaterialIcons.TouchApp)
        });

        // demonstrates using Xaml, Command and databinding
        tabs.Children.Add(new TapInsideFrameXaml
        {
            Title = "XAML binding",
            IconImageSource = TabIcon(MaterialIcons.DataObject)
        });

        return new Window(tabs)
        {
            Title = "Tap Gesture Demo - .NET MAUI"
        };
    }

    static FontImageSource TabIcon(string glyph) =>
        new() { Glyph = glyph, FontFamily = "MaterialIcons", Size = 24 };
}
