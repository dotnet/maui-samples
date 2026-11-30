using System.Windows.Input;
using CustomizeHandlersDemo.Models;

namespace CustomizeHandlersDemo.Views;

public partial class MainPage : ContentPage
{
    public ICommand NavigateCommand { get; private set; }

    public IReadOnlyList<DemoInfo> Demos { get; } =
    [
        new("Customize every Entry", "EntryHandler.Mapper.AppendToMapping", MaterialIcons.Tune,
            typeof(CustomizeEntryPage)),
        new("Customize one Entry", "A mapper customization for a MyEntry subclass", MaterialIcons.CenterFocusStrong,
            typeof(CustomizeSpecificEntryPage)),
        new("Handler lifecycle", "HandlerChanged and HandlerChanging events", MaterialIcons.Autorenew,
            typeof(CustomizeEntryHandlerLifecyclePage)),
        new("Partial methods", "Platform code in partial classes under Platforms", MaterialIcons.Devices,
            typeof(CustomizeEntryPartialMethodsPage)),
    ];

    public MainPage()
    {
        InitializeComponent();

        NavigateCommand = new Command<Type>(
            async (Type pageType) =>
            {
                Page page = (Page)Activator.CreateInstance(pageType);
                await Navigation.PushAsync(page);
            });

        BindingContext = this;
    }
}
