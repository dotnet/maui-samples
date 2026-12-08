using System.Windows.Input;
using SkiaSharpDemos.Models;

namespace SkiaSharpDemos;

public partial class MainPage : ContentPage
{
    public IReadOnlyList<DemoCategory> Categories => DemoCatalog.Categories;

    public int DemoCount => DemoCatalog.DemoCount;

    public ICommand OpenCategoryCommand { get; }

    public MainPage()
    {
        OpenCategoryCommand = new Command<DemoCategory>(
            async category => await Navigation.PushAsync(new CategoryPage(category)));

        InitializeComponent();
        BindingContext = this;
    }
}
