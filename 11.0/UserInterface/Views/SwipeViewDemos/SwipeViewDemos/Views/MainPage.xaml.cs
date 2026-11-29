using System.Windows.Input;
using SwipeViewDemos.Models;

namespace SwipeViewDemos;

public partial class MainPage : ContentPage
{
    public ICommand NavigateCommand { get; private set; }

    public IReadOnlyList<DemoGroup> Groups => DemoCatalog.Groups;

    public int DemoCount => DemoCatalog.DemoCount;

    public MainPage()
    {
        InitializeComponent();

        NavigateCommand = new Command<Type>(async (Type pageType) =>
        {
            Page page = (Page)Activator.CreateInstance(pageType);
            await Navigation.PushAsync(page);
        });
        BindingContext = this;

#if IOS || MACCATALYST
        Loaded += OnLoaded;
#endif
    }

#if IOS || MACCATALYST
    // From iOS 26, a swipe to the right that starts anywhere on a pushed page navigates back,
    // so a SwipeView never sees it and can't reveal its LeftItems. This turns that gesture off,
    // and keeps the swipe from the left edge of the screen for going back.
    void OnLoaded(object sender, EventArgs e)
    {
        if ((OperatingSystem.IsIOSVersionAtLeast(26) || OperatingSystem.IsMacCatalystVersionAtLeast(26)) &&
            (Parent?.Handler as IPlatformViewHandler)?.ViewController is UIKit.UINavigationController navigationController &&
            navigationController.InteractiveContentPopGestureRecognizer is { } contentPopGesture)
        {
            contentPopGesture.Enabled = false;
        }
    }
#endif
}
