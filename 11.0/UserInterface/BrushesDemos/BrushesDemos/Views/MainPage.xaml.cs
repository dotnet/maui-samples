using System.Windows.Input;
using BrushesDemos.Models;

namespace BrushesDemos;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();

        NavigateCommand = new Command<DemoInfo>(async demo =>
        {
            var page = (Page)Activator.CreateInstance(demo.PageType)!;
            await Navigation.PushAsync(page);
        });

        BindingContext = this;
    }

    public IReadOnlyList<DemoGroup> Groups => DemoCatalog.Groups;

    public int DemoCount => DemoCatalog.DemoCount;

    public ICommand NavigateCommand { get; }
}
