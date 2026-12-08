using System.Windows.Input;
using ScaleAndRotate.Models;

namespace ScaleAndRotate;

public partial class HomePage : ContentPage
{
    public ICommand NavigateCommand { get; private set; }

    public IReadOnlyList<DemoInfo> CombinedDemos { get; } =
    [
        new("All transforms", "Scale, Rotation, and anchor properties bound in XAML", MaterialIcons.Tune, typeof(ScaleAndRotatePage)),
    ];

    public IReadOnlyList<DemoInfo> ScaleDemos { get; } =
    [
        new("Scale", "Scale grows or shrinks both axes", MaterialIcons.OpenInFull, typeof(ScaleDemoPage)),
        new("Stretch horizontally", "ScaleX scales along the x-axis", MaterialIcons.SwapHoriz, typeof(ScaleXDemoPage)),
        new("Stretch vertically", "ScaleY scales along the y-axis", MaterialIcons.SwapVert, typeof(ScaleYDemoPage)),
    ];

    public IReadOnlyList<DemoInfo> RotationDemos { get; } =
    [
        new("Rotate", "Rotation turns the view in the plane", MaterialIcons.RotateRight, typeof(RotationDemoPage)),
        new("Tilt on the x-axis", "RotationX rotates the view in 3D", MaterialIcons.ViewInAr, typeof(RotationXDemoPage)),
        new("Turn on the y-axis", "RotationY rotates the view in 3D", MaterialIcons.Flip, typeof(RotationYDemoPage)),
    ];

    public HomePage()
    {
        InitializeComponent();

        NavigateCommand = new Command<Type>(async (pageType) =>
        {
            var page = (Page)Activator.CreateInstance(pageType)!;
            await Navigation.PushAsync(page);
        });

        BindingContext = this;
    }
}
