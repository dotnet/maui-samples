using System.Windows.Input;
using StackLayoutDemos.Models;

namespace StackLayoutDemos;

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
        new("Vertical stack", "Children stack from top to bottom", MaterialIcons.ViewStream,
            typeof(Views.XAML.VerticalStackLayoutPage), typeof(Views.Code.VerticalStackLayoutPage)),
        new("Horizontal stack", "The Orientation property", MaterialIcons.ViewColumn,
            typeof(Views.XAML.HorizontalStackLayoutPage), typeof(Views.Code.HorizontalStackLayoutPage)),
        new("Child spacing", "The Spacing property", MaterialIcons.FormatLineSpacing,
            typeof(Views.XAML.StackLayoutSpacingPage), typeof(Views.Code.StackLayoutSpacingPage)),
        new("Nested stacks", "Horizontal stacks inside a vertical stack", MaterialIcons.Dashboard,
            typeof(Views.XAML.CombinedStackLayoutPage), typeof(Views.Code.CombinedStackLayoutPage)),
        new("Alignment", "HorizontalOptions in a vertical stack", MaterialIcons.AlignHorizontalCenter,
            typeof(Views.XAML.AlignmentPage), typeof(Views.Code.AlignmentPage)),
    ];

    public ICommand NavigateCommand { get; }
}
