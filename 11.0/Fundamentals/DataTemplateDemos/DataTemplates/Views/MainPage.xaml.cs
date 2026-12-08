using System.Windows.Input;
using DataTemplates.Models;

namespace DataTemplates;

public partial class MainPage : ContentPage
{
    public ICommand NavigateCommand { get; private set; }

    public IReadOnlyList<DemoInfo> Demos { get; } =
    [
        new("No data template", "CollectionView displays each item's ToString()", MaterialIcons.Notes,
            typeof(WithoutDataTemplatePage)),
        new("Inline template", "A DataTemplate set as the ItemTemplate", MaterialIcons.ViewList,
            typeof(WithDataTemplatePage)),
        new("Template from a type", "A DataTemplate that creates a ContentView", MaterialIcons.Widgets,
            typeof(WithDataTemplatePageFromType)),
        new("Template selector", "A DataTemplateSelector picks a template per item", MaterialIcons.AltRoute,
            typeof(WithDataTemplateSelectorPage)),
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
