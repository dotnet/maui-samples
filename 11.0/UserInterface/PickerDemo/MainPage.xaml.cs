namespace PickerDemo;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        ThemeSegmentedControl.ItemsSource = (System.Collections.IList)Resources["ThemeItems"];
        var currentTheme = Application.Current!.RequestedTheme;
        ThemeSegmentedControl.SelectedIndex = currentTheme == AppTheme.Light ? 0 : 1;
    }

    private void SfSegmentedControl_SelectionChanged(object sender, Syncfusion.Maui.Toolkit.SegmentedControl.SelectionChangedEventArgs e)
    {
        Application.Current!.UserAppTheme = e.NewIndex == 0 ? AppTheme.Light : AppTheme.Dark;
    }
}