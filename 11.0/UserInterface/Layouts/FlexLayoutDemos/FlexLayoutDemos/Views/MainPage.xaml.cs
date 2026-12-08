using System.Windows.Input;
using FlexLayoutDemos.Models;

namespace FlexLayoutDemos;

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
        new("Simple stack", "Direction, AlignItems, and JustifyContent", MaterialIcons.ViewAgenda,
            typeof(Views.SimpleStackPage)),
        new("Photo wrapping", "Wrap children onto new rows", MaterialIcons.PhotoLibrary,
            typeof(Views.PhotoWrappingPage)),
        new("Holy grail layout", "Nested FlexLayouts with Grow, Basis, and Order", MaterialIcons.ViewQuilt,
            typeof(Views.HolyGrailLayoutPage)),
        new("Catalog items", "Cards that grow, reorder, and align their children", MaterialIcons.Storefront,
            typeof(Views.CatalogItemsPage)),
        new("Experiment", "Try every FlexLayout property", MaterialIcons.Tune,
            typeof(Views.ExperimentPage)),
        new("Basis experiment", "The FlexLayout.Basis attached property", MaterialIcons.Straighten,
            typeof(Views.BasisExperimentPage)),
        new("Grow experiment", "The FlexLayout.Grow attached property", MaterialIcons.OpenInFull,
            typeof(Views.GrowExperimentPage)),
        new("Shrink experiment", "The FlexLayout.Shrink attached property", MaterialIcons.CloseFullscreen,
            typeof(Views.ShrinkExperimentPage)),
    ];

    public ICommand NavigateCommand { get; }
}
