using System.Windows.Input;
using ControlTemplateDemos.Models;

namespace ControlTemplateDemos;

public partial class MainPage : ContentPage
{
    public ICommand NavigateCommand { get; private set; }

    static readonly Brush ControlAccent = new SolidColorBrush(AppResources.Color("Violet"));
    static readonly Brush PageAccent = new SolidColorBrush(AppResources.Color("Teal"));

    public IReadOnlyList<DemoInfo> ControlDemos { get; } =
    [
        new("TemplateBinding", "Template parameters with TemplateBinding", MaterialIcons.Link,
            typeof(TemplateBindingCardViewPage), ControlAccent),
        new("RelativeSource binding", "Bind to the TemplatedParent", MaterialIcons.AccountTree,
            typeof(RelativeSourceBindingCardViewPage), ControlAccent),
        new("Template in a style", "An implicit Style sets ControlTemplate", MaterialIcons.Style,
            typeof(ControlTemplateStylePage), ControlAccent),
        new("Redefine a control's UI", "Replace a ContentView's XAML UI", MaterialIcons.ViewAgenda,
            typeof(ReplaceTemplateCardViewPage), ControlAccent),
        new("Bind to a viewmodel", "RelativeSource AncestorType in a template", MaterialIcons.Groups,
            typeof(BindToViewModelPage), ControlAccent),
    ];

    public IReadOnlyList<DemoInfo> PageDemos { get; } =
    [
        new("ContentPresenter", "Show page content inside a template", MaterialIcons.WebAsset,
            typeof(ContentPresenterPage), PageAccent),
        new("Change template at runtime", "GetTemplateChild in OnApplyTemplate", MaterialIcons.FindInPage,
            typeof(AccessTemplateElementPage), PageAccent),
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
