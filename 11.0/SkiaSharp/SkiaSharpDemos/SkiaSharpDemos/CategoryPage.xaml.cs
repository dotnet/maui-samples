using System.Windows.Input;
using SkiaSharpDemos.Models;

namespace SkiaSharpDemos;

public partial class CategoryPage : ContentPage
{
    public DemoCategory Category { get; }

    public ICommand OpenDemoCommand { get; }

    public CategoryPage(DemoCategory category)
    {
        Category = category;
        OpenDemoCommand = new Command<DemoInfo>(async demo =>
        {
            Page page = (Page)Activator.CreateInstance(demo.PageType)!;
            await Navigation.PushAsync(page);
        });

        InitializeComponent();
        BindingContext = this;
    }
}
