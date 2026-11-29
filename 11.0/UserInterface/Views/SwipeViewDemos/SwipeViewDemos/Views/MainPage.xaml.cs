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
    // so a SwipeView never sees it and can't reveal its LeftItems. This makes that back swipe
    // wait until the swipe gesture of each SwipeView on a pushed page fails. Anywhere else on
    // the page, a swipe to the right still navigates back.
    void OnLoaded(object sender, EventArgs e)
    {
        if (Parent is NavigationPage navigationPage)
        {
            navigationPage.Pushed -= OnPushed;
            navigationPage.Pushed += OnPushed;
        }
    }

    void OnPushed(object sender, NavigationEventArgs e)
    {
        if ((OperatingSystem.IsIOSVersionAtLeast(26) || OperatingSystem.IsMacCatalystVersionAtLeast(26)) &&
            (Parent?.Handler as IPlatformViewHandler)?.ViewController is UIKit.UINavigationController navigationController &&
            navigationController.InteractiveContentPopGestureRecognizer is { } backSwipe)
        {
            foreach (SwipeView swipeView in e.Page.GetVisualTreeDescendants().OfType<SwipeView>())
            {
                if (swipeView.Handler?.PlatformView is UIKit.UIView platformView && platformView.GestureRecognizers is { } gestures)
                {
                    foreach (UIKit.UIPanGestureRecognizer swipeGesture in gestures.OfType<UIKit.UIPanGestureRecognizer>())
                        backSwipe.RequireGestureRecognizerToFail(swipeGesture);
                }
            }
        }
    }
#endif
}
