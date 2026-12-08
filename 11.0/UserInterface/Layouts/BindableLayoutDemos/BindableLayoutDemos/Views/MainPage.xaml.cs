using System.Windows.Input;
using BindableLayoutDemos.Models;

namespace BindableLayoutDemos;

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
        new("Profile", "ItemTemplate and ItemTemplateSelector", MaterialIcons.AccountCircle,
            typeof(Views.UserProfilePage)),
        new("Empty view string", "EmptyView set to a string", MaterialIcons.ShortText,
            typeof(Views.UserProfileEmptyViewNullPage)),
        new("Load data later", "EmptyView until ItemsSource is set", MaterialIcons.HourglassTop,
            typeof(Views.UserProfileEmptyViewLoadSimulationPage)),
        new("Empty view with views", "EmptyView set to a layout", MaterialIcons.ViewAgenda,
            typeof(Views.UserProfileEmptyViewWithMultipleViewsPage)),
        new("Empty view template", "The EmptyViewTemplate property", MaterialIcons.Article,
            typeof(Views.UserProfileEmptyViewTemplatePage)),
        new("Template selector", "EmptyViewTemplate with a DataTemplateSelector", MaterialIcons.AltRoute,
            typeof(Views.UserProfileEmptyViewTemplateSelectorPage)),
        new("Swap the empty view", "SetEmptyView at runtime", MaterialIcons.SwapHoriz,
            typeof(Views.UserProfileEmptyViewSwapPage)),
    ];

    public ICommand NavigateCommand { get; }
}
