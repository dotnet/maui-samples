using System.Windows.Input;
using IndicatorViewDemos.Models;

namespace IndicatorViewDemos;

public partial class MainPage : ContentPage
{
    public ICommand NavigateCommand { get; private set; }

    public IReadOnlyList<DemoGroup> Groups => DemoCatalog.Groups;

    public int DemoCount => DemoCatalog.DemoCount;

    public MainPage()
    {
        InitializeComponent();

        NavigateCommand = new Command<Type>(async (Type pageType) =>
        {
            Page page = (Page)Activator.CreateInstance(pageType);
            await Navigation.PushAsync(page);
        });
        BindingContext = this;
    }
}
