using System.Windows.Input;
using VideoDemos.Models;

namespace VideoDemos.Views;

public partial class MainPage : ContentPage
{
    public ICommand NavigateCommand { get; private set; }

    public IReadOnlyList<DemoInfo> SourceDemos { get; } =
    [
        new("Play a web video", "A Video control with a URL as its Source", MaterialIcons.Public,
            typeof(PlayWebVideoPage)),
        new("Select a web video", "Set Source when a CollectionView selection changes", MaterialIcons.PlaylistPlay,
            typeof(SelectWebVideoPage)),
        new("Bind to the Video control", "Bind Source to the selected item of a CollectionView", MaterialIcons.Link,
            typeof(BindToVideoPlayerPage)),
        new("Play a video resource", "A ResourceVideoSource for a file in Resources/Raw", MaterialIcons.Inventory2,
            typeof(PlayVideoResourcePage)),
        new("Play a library video", "MediaPicker and a FileVideoSource", MaterialIcons.VideoLibrary,
            typeof(PlayLibraryVideoPage)),
    ];

    public IReadOnlyList<DemoInfo> TransportDemos { get; } =
    [
        new("Custom transport controls", "Buttons that call Play, Pause, and Stop", MaterialIcons.SmartDisplay,
            typeof(CustomTransportPage)),
        new("Custom position bar", "A PositionSlider bound to Position and Duration", MaterialIcons.LinearScale,
            typeof(CustomPositionBarPage)),
    ];

    public MainPage()
    {
        InitializeComponent();

        NavigateCommand = new Command<Type>(async (Type pageType) =>
        {
            Page page = (Page)Activator.CreateInstance(pageType);
            await Navigation.PushAsync(page);
        });
        BindingContext = this;
    }
}
