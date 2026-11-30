namespace TitleBarDemo;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        // Styles for the search field and buttons in the title bar (Resources/Styles/TitleBarStyles.xaml).
        titleBar.Resources = new TitleBarStyles();
    }

}
