using System.Windows.Input;
using WorkingWithFonts.Models;

namespace WorkingWithFonts;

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
        new("Fonts", "FontFamily, FontAttributes, FontSize, and Spans", MaterialIcons.FontDownload,
            typeof(FontPageXaml), typeof(FontPageCs)),
    ];

    public ICommand NavigateCommand { get; }
}
