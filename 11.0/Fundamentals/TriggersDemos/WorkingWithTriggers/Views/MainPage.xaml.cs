using System.Windows.Input;
using WorkingWithTriggers.Models;

namespace WorkingWithTriggers;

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

    public IReadOnlyList<DemoInfo> TriggerDemos { get; } =
    [
        new("Property trigger", "A Trigger on Entry.IsFocused", MaterialIcons.FormatColorFill, typeof(PropertyTriggerXaml)),
        new("Data trigger", "A DataTrigger bound to Text.Length", MaterialIcons.Link, typeof(DataTriggerXaml)),
        new("Event trigger", "An EventTrigger runs a TriggerAction", MaterialIcons.Bolt, typeof(EventTriggerXaml)),
        new("Multi-trigger", "A MultiTrigger with BindingConditions", MaterialIcons.Checklist, typeof(MultiTriggerXaml)),
        new("Enter and exit actions", "Trigger.EnterActions and ExitActions", MaterialIcons.Animation, typeof(EnterExitActionXaml)),
        new("Event trigger in a style", "An EventTrigger in Style.Triggers", MaterialIcons.Style, typeof(OnClickEventTriggerXaml)),
    ];

    public IReadOnlyList<DemoInfo> StateTriggerDemos { get; } =
    [
        new("State trigger", "A StateTrigger bound to a view model", MaterialIcons.ToggleOn, typeof(StateTriggerDemoPage)),
        new("Adaptive trigger", "An AdaptiveTrigger on window width", MaterialIcons.AspectRatio, typeof(AdaptiveTriggerDemoPage)),
        new("Compare state trigger", "A CompareStateTrigger on IsChecked", MaterialIcons.CompareArrows, typeof(CompareStateTriggerDemoPage)),
        new("Device state trigger", "A DeviceStateTrigger per platform", MaterialIcons.Devices, typeof(DeviceStateTriggerDemoPage)),
        new("Orientation trigger", "An OrientationStateTrigger", MaterialIcons.ScreenRotation, typeof(OrientationStateTriggerDemoPage)),
    ];

    public ICommand NavigateCommand { get; }
}
