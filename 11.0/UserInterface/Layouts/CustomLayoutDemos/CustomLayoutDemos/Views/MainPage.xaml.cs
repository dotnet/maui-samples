using System.Windows.Input;
using CustomLayoutDemos.Models;

namespace CustomLayoutDemos;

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
        new("Cascade layout", "A StackLayout with a custom layout manager", MaterialIcons.AutoAwesomeMotion,
            typeof(Views.CascadeLayoutPage)),
        new("Column layout", "The ColumnLayout.Fill attached property", MaterialIcons.ViewAgenda,
            typeof(Views.ColumnLayoutPage)),
        new("Content column layout", "A Layout that implements IGridLayout", MaterialIcons.WebAsset,
            typeof(Views.ContentColumnLayoutPage)),
        new("Customized grid", "Replace a layout manager with ILayoutManagerFactory", MaterialIcons.GridOn,
            typeof(Views.CustomizedGridPage)),
        new("Horizontal wrap layout", "Children wrap onto new rows", MaterialIcons.WrapText,
            typeof(Views.HorizontalWrapLayoutPage)),
        new("ZStack layout", "Children overlap one another", MaterialIcons.Layers,
            typeof(Views.ZStackLayoutPage)),
    ];

    public ICommand NavigateCommand { get; }
}
