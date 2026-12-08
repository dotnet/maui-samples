using System.Windows.Input;
using AbsoluteLayoutDemos.Models;

namespace AbsoluteLayoutDemos;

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
        new("Stylish header", "Absolute position and size", MaterialIcons.Title,
            typeof(Views.XAML.StylishHeaderDemoPage), typeof(Views.Code.StylishHeaderDemoPage)),
        new("Proportional position", "LayoutFlags PositionProportional", MaterialIcons.ControlCamera,
            typeof(Views.XAML.ProportionalDemoPage), typeof(Views.Code.ProportionalDemoPage)),
        new("Chessboard", "Proportional position and size", MaterialIcons.GridOn,
            typeof(Views.XAML.ChessboardDemoPage), typeof(Views.Code.ChessboardDemoPage)),
        new("Proportional coordinates", "Convert fractional rectangles to layout bounds", MaterialIcons.Calculate,
            typeof(Views.XAML.ProportionalCoordinateCalcDemoPage), typeof(Views.Code.ProportionalCoordinateCalcDemoPage)),
        new("Simple overlay", "Overlap children to show a busy overlay", MaterialIcons.Layers,
            typeof(Views.XAML.SimpleOverlayDemoPage), typeof(Views.Code.SimpleOverlayDemoPage)),
        new("Bouncing text", "Animate proportional positions", MaterialIcons.Animation,
            typeof(Views.XAML.BouncingTextDemoPage), typeof(Views.Code.BouncingTextDemoPage)),
    ];

    public ICommand NavigateCommand { get; }
}
