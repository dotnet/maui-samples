using System.Windows.Input;
using GridDemos.Models;

namespace GridDemos;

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
        new("Rows and columns", "RowDefinitions and ColumnDefinitions", MaterialIcons.GridOn,
            typeof(Views.XAML.BasicGridPage), typeof(Views.Code.BasicGridPage)),
        new("Simplified syntax", "Rows and columns as comma-separated values", MaterialIcons.Code,
            typeof(Views.XAML.BasicGridSimplifiedSyntaxPage)),
        new("Grid spacing", "The RowSpacing and ColumnSpacing properties", MaterialIcons.GridView,
            typeof(Views.XAML.GridSpacingPage), typeof(Views.Code.GridSpacingPage)),
        new("Grid alignment", "HorizontalOptions and VerticalOptions in cells", MaterialIcons.Apps,
            typeof(Views.XAML.GridAlignmentPage), typeof(Views.Code.GridAlignmentPage)),
        new("Nested grids", "A Grid of color sliders inside a Grid", MaterialIcons.Tune,
            typeof(Views.XAML.ColorSlidersGridPage), typeof(Views.Code.ColorSlidersGridPage)),
        new("Calculator", "A keypad layout with Grid.ColumnSpan", MaterialIcons.Calculate,
            typeof(Views.XAML.CalculatorPage), typeof(Views.Code.CalculatorPage)),
    ];

    public ICommand NavigateCommand { get; }
}
