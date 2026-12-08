namespace FlyoutPageNavigation;

public partial class MainPage : FlyoutPage
{
    public MainPage()
    {
        InitializeComponent();

        flyoutPage.collectionView.SelectionChanged += OnSelectionChanged;

        if (DeviceInfo.Platform == DevicePlatform.WinUI)
        {
            FlyoutLayoutBehavior = FlyoutLayoutBehavior.Popover;
        }
    }

    void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        var item = e.CurrentSelection.FirstOrDefault() as FlyoutPageItem;
        if (item != null)
        {
            Detail = new NavigationPage((Page)Activator.CreateInstance(item.TargetType)!);
            flyoutPage.collectionView.SelectedItem = null;
            if (!((IFlyoutPageController)this).ShouldShowSplitMode)
                IsPresented = false;
        }
    }
}
