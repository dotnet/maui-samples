using System.Windows.Input;
using Animations.Models;

namespace Animations;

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
        new("Fade", "FadeToAsync animates Opacity", MaterialIcons.Opacity, typeof(FadePage)),
        new("Cancel", "Stop FadeToAsync early with a CancellationToken", MaterialIcons.Cancel, typeof(CancelPage)),
        new("Rotate", "RotateToAsync combined with TranslateToAsync", MaterialIcons.RotateRight, typeof(RotatePage)),
        new("Scale", "ScaleToAsync with spring easing", MaterialIcons.ZoomOutMap, typeof(ScalePage)),
        new("Translate", "TranslateToAsync and ScaleToAsync together", MaterialIcons.OpenWith, typeof(TranslatePage)),
        new("Custom animation", "A ColorTo extension method built on Animate", MaterialIcons.Palette, typeof(CustomAnimationPage)),
        new("Easings", "Built-in and custom Easing functions", MaterialIcons.ShowChart, typeof(EasingsPage)),
    ];

    public ICommand NavigateCommand { get; }
}
